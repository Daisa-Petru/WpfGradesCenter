using WpfGradesCenter.Models;

namespace WpfGradesCenter.Repositories
{
    /// <summary>
    /// Single in-memory implementation of both repositories.
    /// All changes are lost when the app closes.
    /// </summary>
    public class InMemoryRepository : IUserRepository, IGradeRepository
    {
        private readonly IReadOnlyList<User> _users;
        private readonly List<GradeEntry> _grades;
        private int _nextId;

        public InMemoryRepository(IReadOnlyList<User> users, List<GradeEntry> grades)
        {
            _users  = users;
            _grades = grades;
            _nextId = grades.Count > 0 ? grades.Max(g => g.Id) + 1 : 1;
        }

        //  IUserRepository

        public Task<User?> GetUserByEmail(string email) =>
            Task.FromResult(_users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));

        public Task<IReadOnlyList<string>> GetStudentEmailsBySubject(Guid subjectId) =>
            Task.FromResult<IReadOnlyList<string>>(
                _users
                    .OfType<Student>()
                    .Where(s => s.Subjects.Any(sub => sub.Id == subjectId))
                    .Select(s => s.Email)
                    .ToList());

        //  IGradeRepository

        public Task<GradeEntry?> GetGradeById(int id) =>
            Task.FromResult(_grades.FirstOrDefault(g => g.Id == id));

        public Task<IReadOnlyList<GradeEntry>> GetGradesByStudent(string studentEmail) =>
            Task.FromResult<IReadOnlyList<GradeEntry>>(
                _grades.Where(g => g.StudentEmail.Equals(studentEmail, StringComparison.OrdinalIgnoreCase)).ToList());

        public Task<GradeEntry> InsertGradeEntry(GradeEntry grade)
        {
            var withId = new GradeEntry(
                _nextId++,
                grade.StudentEmail,
                grade.TeacherEmail,
                grade.Subject,
                grade.Grade,
                grade.Date,
                grade.Description,
                grade.Weight);
            _grades.Add(withId);
            return Task.FromResult(withId);
        }

        public Task<bool> UpdateGradeEntry(GradeEntry grade)
        {
            var index = _grades.FindIndex(g => g.Id == grade.Id);
            if (index < 0) return Task.FromResult(false);
            _grades[index] = grade;
            return Task.FromResult(true);
        }

        public Task<bool> DeleteGradeEntry(int gradeId)
        {
            var index = _grades.FindIndex(g => g.Id == gradeId);
            if (index < 0) return Task.FromResult(false);
            _grades.RemoveAt(index);
            return Task.FromResult(true);
        }

        public Task<IReadOnlyList<double>> GetFinalGradesBySubject(Guid subjectId) =>
            Task.FromResult<IReadOnlyList<double>>(
                _grades
                    .Where(g => g.Subject.Id == subjectId)
                    .GroupBy(g => g.StudentEmail)
                    .Select(group => Math.Min(10.0, group.Sum(g => g.Grade * g.Weight)))
                    .OrderBy(v => v)
                    .ToList());

        public Task<IReadOnlyList<GradeEntry>> GetPartialGradesBySubject(Guid subjectId) =>
            Task.FromResult<IReadOnlyList<GradeEntry>>(
                _grades.Where(g => g.Subject.Id == subjectId).ToList());

        public Task<IReadOnlyList<GradeEntry>> GetGradesByHeader(
            Guid subjectId, DateOnly date, string description, double weight) =>
            Task.FromResult<IReadOnlyList<GradeEntry>>(
                _grades
                    .Where(g =>
                        g.Subject.Id == subjectId &&
                        g.Date == date &&
                        g.Description.Equals(description, StringComparison.OrdinalIgnoreCase) &&
                        Math.Abs(g.Weight - weight) < 1e-9)
                    .ToList());

        public Task<IReadOnlyList<double>> GetFinalYearGradesByGroupPrefix(
            string groupPrefix, IReadOnlyList<Subject> subjects)
        {
            var students = _users
                .OfType<Student>()
                .Where(s => s.Group.StartsWith(groupPrefix, StringComparison.OrdinalIgnoreCase))
                .ToList();

            const double totalYearCredits = 60.0;

            return Task.FromResult<IReadOnlyList<double>>(
                students
                    .Select(student =>
                    {
                        double weightedSum = 0;
                        foreach (var subject in subjects)
                        {
                            var final = Math.Min(10.0, _grades
                                .Where(g =>
                                    g.StudentEmail.Equals(student.Email, StringComparison.OrdinalIgnoreCase) &&
                                    g.Subject.Id == subject.Id)
                                .Sum(g => g.Grade * g.Weight));
                            weightedSum += final * subject.Credits;
                        }
                        return Math.Min(10.0, weightedSum / totalYearCredits);
                    })
                    .OrderBy(v => v)
                    .ToList());
        }
    }
}

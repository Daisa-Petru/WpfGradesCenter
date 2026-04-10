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

        public User? GetUserByEmail(string email) =>
            _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        public IReadOnlyList<string> GetStudentEmailsBySubject(Guid subjectId) =>
            _users
                .OfType<Student>()
                .Where(s => s.Subjects.Any(sub => sub.Id == subjectId))
                .Select(s => s.Email)
                .ToList();

        //  IGradeRepository ─

        public GradeEntry? GetGradeById(int id) =>
            _grades.FirstOrDefault(g => g.Id == id);

        public IReadOnlyList<GradeEntry> GetGradesByStudent(string studentEmail) =>
            _grades.Where(g => g.StudentEmail.Equals(studentEmail, StringComparison.OrdinalIgnoreCase)).ToList();

        public GradeEntry InsertGradeEntry(GradeEntry grade)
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
            return withId;
        }

        public bool UpdateGradeEntry(GradeEntry grade)
        {
            var index = _grades.FindIndex(g => g.Id == grade.Id);
            if (index < 0) return false;
            _grades[index] = grade;
            return true;
        }

        public bool DeleteGradeEntry(int gradeId)
        {
            var index = _grades.FindIndex(g => g.Id == gradeId);
            if (index < 0) return false;
            _grades.RemoveAt(index);
            return true;
        }

        public IReadOnlyList<double> GetFinalGradesBySubject(Guid subjectId)
        {
            return _grades
                .Where(g => g.Subject.Id == subjectId)
                .GroupBy(g => g.StudentEmail)
                .Select(group => Math.Min(10.0, group.Sum(g => g.Grade * g.Weight)))
                .OrderBy(v => v)
                .ToList();
        }

        public IReadOnlyList<GradeEntry> GetPartialGradesBySubject(Guid subjectId) =>
            _grades.Where(g => g.Subject.Id == subjectId).ToList();

        public IReadOnlyList<GradeEntry> GetGradesByHeader(
            Guid subjectId, DateOnly date, string description, double weight) =>
            _grades
                .Where(g =>
                    g.Subject.Id == subjectId &&
                    g.Date == date &&
                    g.Description.Equals(description, StringComparison.OrdinalIgnoreCase) &&
                    Math.Abs(g.Weight - weight) < 1e-9)
                .ToList();

        public IReadOnlyList<double> GetFinalYearGradesByGroupPrefix(
            string groupPrefix, IReadOnlyList<Subject> subjects)
        {
            var students = _users
                .OfType<Student>()
                .Where(s => s.Group.StartsWith(groupPrefix, StringComparison.OrdinalIgnoreCase))
                .ToList();

            const double totalYearCredits = 60.0;

            return students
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
                .ToList();
        }
    }
}

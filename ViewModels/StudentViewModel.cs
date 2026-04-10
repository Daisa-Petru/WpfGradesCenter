using WpfGradesCenter.Models;
using WpfGradesCenter.Repositories;

namespace WpfGradesCenter.ViewModels
{
    public class StudentViewModel
    {
        public string StudentName { get; }
        public IReadOnlyList<YearState> Years { get; }

        /// <summary>
        /// Raised when the user clicks a Distribution button.
        /// The View subscribes and opens <see cref="WpfGradesCenter.Views.DistributionWindow"/>.
        /// </summary>
        public event Action<DistributionState>? DistributionRequested;

        public StudentViewModel()
        {
            var student   = (Student)UserSession.CurrentUser!;
            StudentName   = student.Name;

            var gradeRepo = UserSession.GradeRepository;
            var userRepo  = UserSession.UserRepository;
            var allGrades = gradeRepo.GetGradesByStudent(student.Email);

            Action<DistributionState> onDist = s => DistributionRequested?.Invoke(s);

            var subjectStates = student.Subjects
                .Select(s => BuildSubjectState(s, allGrades, gradeRepo, userRepo, onDist))
                .ToList();

            Years = subjectStates
                .GroupBy(s => s.Year)
                .OrderByDescending(g => g.Key)
                .Select(g => BuildYearState(g.Key, g.ToList(), gradeRepo, student, onDist))
                .ToList();
        }

        //  Builders 

        private static SubjectState BuildSubjectState(
            Subject subject,
            IReadOnlyList<GradeEntry> allGrades,
            IGradeRepository gradeRepo,
            IUserRepository  userRepo,
            Action<DistributionState> onDistribution)
        {
            var subjectGrades = allGrades
                .Where(g => g.Subject.Id == subject.Id)
                .OrderBy(g => g.Date)
                .ToList();

            double finalGrade  = Math.Min(10.0, subjectGrades.Sum(g => g.Grade * g.Weight));
            string teacherName = userRepo.GetUserByEmail(
                                     subjectGrades.FirstOrDefault()?.TeacherEmail ?? string.Empty)
                                 ?.Name ?? "Unknown";

            var gradeRows        = subjectGrades
                .Select(g => new GradeRowState(g.Grade, g.Description, g.Date, g.Weight))
                .ToList();
            var allStudentFinals = gradeRepo.GetFinalGradesBySubject(subject.Id);

            return new SubjectState(
                subject.Title, teacherName, subject.Year, subject.Credits,
                finalGrade, gradeRows, allStudentFinals, finalGrade,
                onDistribution);
        }

        private static YearState BuildYearState(
            int year,
            List<SubjectState> subjects,
            IGradeRepository gradeRepo,
            Student student,
            Action<DistributionState> onDistribution)
        {
            double yearAverage      = Math.Min(10.0, subjects.Sum(s => s.FinalGrade * s.Credits) / 60.0);
            var    yearSubjectModels = student.Subjects.Where(s => s.Year == year).ToList();
            var    yearDist          = gradeRepo.GetFinalYearGradesByGroupPrefix(student.Group, yearSubjectModels);

            return new YearState(year, yearAverage, subjects, yearDist, yearAverage, onDistribution);
        }
    }
}

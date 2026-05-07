using WpfGradesCenter.Models;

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

        private StudentViewModel(string name, IReadOnlyList<YearState> years)
        {
            StudentName = name;
            Years       = years;
        }

        public static async Task<StudentViewModel> CreateAsync()
        {
            var student   = (Student)UserSession.CurrentUser!;
            var allGrades = await UserSession.GradeRepository.GetGradesByStudent(student.Email);

            // Late-bound reference: closures capture vmRef; it is set before any command fires.
            StudentViewModel? vmRef = null;
            Action<DistributionState> onDist = s => vmRef!.DistributionRequested?.Invoke(s);

            var subjectStates = new List<SubjectState>();
            foreach (var subject in student.Subjects)
                subjectStates.Add(await BuildSubjectStateAsync(subject, allGrades, onDist));

            var years = new List<YearState>();
            foreach (var g in subjectStates.GroupBy(s => s.Year).OrderByDescending(g => g.Key))
                years.Add(await BuildYearStateAsync(g.Key, g.ToList(), student, onDist));

            var vm = new StudentViewModel(student.Name, years);
            vmRef = vm;
            return vm;
        }

        private static async Task<SubjectState> BuildSubjectStateAsync(
            Subject subject,
            IReadOnlyList<GradeEntry> allGrades,
            Action<DistributionState> onDistribution)
        {
            var subjectGrades = allGrades
                .Where(g => g.Subject.Id == subject.Id)
                .OrderBy(g => g.Date)
                .ToList();

            double finalGrade  = Math.Min(10.0, subjectGrades.Sum(g => g.Grade * g.Weight));
            string teacherName = (await UserSession.UserRepository.GetUserByEmail(
                                      subjectGrades.FirstOrDefault()?.TeacherEmail ?? string.Empty))
                                 ?.Name ?? "Unknown";

            var gradeRows        = subjectGrades
                .Select(g => new GradeRowState(g.Grade, g.Description, g.Date, g.Weight))
                .ToList();
            var allStudentFinals = await UserSession.GradeRepository.GetFinalGradesBySubject(subject.Id);

            return new SubjectState(
                subject.Title, teacherName, subject.Year, subject.Credits,
                finalGrade, gradeRows, allStudentFinals, finalGrade,
                onDistribution);
        }

        private static async Task<YearState> BuildYearStateAsync(
            int year,
            List<SubjectState> subjects,
            Student student,
            Action<DistributionState> onDistribution)
        {
            double yearAverage       = Math.Min(10.0, subjects.Sum(s => s.FinalGrade * s.Credits) / 60.0);
            var    yearSubjectModels = student.Subjects.Where(s => s.Year == year).ToList();
            var    yearDist          = await UserSession.GradeRepository
                                           .GetFinalYearGradesByGroupPrefix(student.Group, yearSubjectModels);

            return new YearState(year, yearAverage, subjects, yearDist, yearAverage, onDistribution);
        }
    }
}

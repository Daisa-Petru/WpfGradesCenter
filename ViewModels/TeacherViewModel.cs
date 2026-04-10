using System.Windows.Input;
using WpfGradesCenter.Models;

namespace WpfGradesCenter.ViewModels
{
    //  Subject card shown in the teacher's main window ─

    public class SubjectCardState
    {
        public string SubjectName { get; }
        public string SubtitleLine { get; }

        public ICommand ShowDistributionCommand { get; }
        public ICommand OpenCommand             { get; }

        public SubjectCardState(string name, string subtitle, Action showDist, Action open)
        {
            SubjectName            = name;
            SubtitleLine           = subtitle;
            ShowDistributionCommand = new RelayCommand(() => showDist());
            OpenCommand            = new RelayCommand(() => open());
        }
    }

    //  Teacher ViewModel ─

    public class TeacherViewModel
    {
        public string TeacherName { get; }
        public IReadOnlyList<SubjectCardState> Subjects { get; }

        public event Action<ClassTableViewModel>? ClassTableRequested;
        public event Action<DistributionState>?  DistributionRequested;

        public TeacherViewModel()
        {
            var teacher = (Teacher)UserSession.CurrentUser!;
            TeacherName = teacher.Name;

            Subjects = teacher.Subjects
                .Select(s => BuildCard(s, teacher))
                .ToList();
        }

        private SubjectCardState BuildCard(Subject subject, Teacher teacher)
        {
            var studentCount = UserSession.UserRepository
                .GetStudentEmailsBySubject(subject.Id).Count;

            var allFinals = UserSession.GradeRepository.GetFinalGradesBySubject(subject.Id);

            string subtitle = $"Year {subject.Year}  ·  {subject.Credits} credits  ·  {studentCount} students";

            return new SubjectCardState(
                subject.Title,
                subtitle,
                showDist: () => DistributionRequested?.Invoke(
                    new DistributionState(subject.Title, allFinals, null)),
                open: () => ClassTableRequested?.Invoke(
                    new ClassTableViewModel(subject, teacher.Email)));
        }
    }
}

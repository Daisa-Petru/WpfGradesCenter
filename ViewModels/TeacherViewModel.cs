using System.Windows.Input;
using WpfGradesCenter.Models;

namespace WpfGradesCenter.ViewModels
{
    //  Subject card shown in the teacher's main window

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

    //  Teacher ViewModel

    public class TeacherViewModel
    {
        public string TeacherName { get; }
        public IReadOnlyList<SubjectCardState> Subjects { get; }

        // View receives (subject, teacherEmail) and performs the async CreateAsync itself.
        public event Action<Subject, string>? ClassTableRequested;
        public event Action<DistributionState>? DistributionRequested;

        private TeacherViewModel(string name, IReadOnlyList<SubjectCardState> subjects)
        {
            TeacherName = name;
            Subjects    = subjects;
        }

        public static async Task<TeacherViewModel> CreateAsync()
        {
            var teacher = (Teacher)UserSession.CurrentUser!;

            // Late-bound reference: closures capture vmRef; it is set before any command fires.
            TeacherViewModel? vmRef = null;

            var cards = new List<SubjectCardState>();
            foreach (var subject in teacher.Subjects)
            {
                var count     = (await UserSession.UserRepository.GetStudentEmailsBySubject(subject.Id)).Count;
                var allFinals = await UserSession.GradeRepository.GetFinalGradesBySubject(subject.Id);

                string subtitle  = $"Year {subject.Year}  ·  {subject.Credits} credits  ·  {count} students";
                var capturedSubj = subject;

                cards.Add(new SubjectCardState(
                    subject.Title,
                    subtitle,
                    showDist: () => vmRef!.DistributionRequested?.Invoke(
                        new DistributionState(capturedSubj.Title, allFinals, null)),
                    open: () => vmRef!.ClassTableRequested?.Invoke(capturedSubj, teacher.Email)));
            }

            var vm = new TeacherViewModel(teacher.Name, cards);
            vmRef = vm;
            return vm;
        }
    }
}

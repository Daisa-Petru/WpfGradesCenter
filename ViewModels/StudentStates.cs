using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace WpfGradesCenter.ViewModels
{
    //  Immutable: one partial grade row 

    public class GradeRowState
    {
        public double   Grade            { get; }
        public string   FormattedGrade   => Grade.ToString("F2");
        public string   Description      { get; }
        public DateOnly Date             { get; }
        public string   FormattedDate    => Date.ToString("dd MMM yyyy");
        public double   Weight           { get; }
        public string   FormattedWeight  => $"{Weight * 100:F0}%";

        public GradeRowState(double grade, string description, DateOnly date, double weight)
        {
            Grade       = grade;
            Description = description;
            Date        = date;
            Weight      = weight;
        }
    }

    //  One subject (mutable only for IsExpanded) ─

    public class SubjectState : INotifyPropertyChanged
    {
        public string                      SubjectName             { get; }
        public string                      TeacherName             { get; }
        public int                         Year                    { get; }
        public int                         Credits                 { get; }
        public double                      FinalGrade              { get; }
        public string                      FormattedFinalGrade     => FinalGrade.ToString("F2");
        public IReadOnlyList<GradeRowState> Grades                 { get; }

        public IReadOnlyList<double>       AllStudentFinals        { get; }
        public double                      StudentFinalGrade       { get; }

        private bool _isExpanded;
        public bool IsExpanded
        {
            get => _isExpanded;
            set { _isExpanded = value; OnPropertyChanged(); OnPropertyChanged(nameof(ExpandSymbol)); }
        }

        public string   ExpandSymbol            => IsExpanded ? "▲" : "▼";
        public ICommand ToggleExpandCommand     { get; }
        public ICommand ShowDistributionCommand { get; }

        public SubjectState(
            string subjectName, string teacherName, int year, int credits,
            double finalGrade, IReadOnlyList<GradeRowState> grades,
            IReadOnlyList<double> allStudentFinals, double studentFinalGrade,
            Action<DistributionState> showDistribution)
        {
            SubjectName          = subjectName;
            TeacherName          = teacherName;
            Year                 = year;
            Credits              = credits;
            FinalGrade           = finalGrade;
            Grades               = grades;
            AllStudentFinals     = allStudentFinals;
            StudentFinalGrade    = studentFinalGrade;
            ToggleExpandCommand  = new RelayCommand(() => IsExpanded = !IsExpanded);
            ShowDistributionCommand = new RelayCommand(() =>
                showDistribution(new DistributionState(subjectName, allStudentFinals, studentFinalGrade)));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    //  One academic year ─

    public class YearState
    {
        public int                         Year                  { get; }
        public string                      YearLabel             => $"Year {Year}";
        public double                      YearAverage           { get; }
        public string                      FormattedYearAverage  => YearAverage.ToString("F2");
        public IReadOnlyList<SubjectState> Subjects              { get; }

        public IReadOnlyList<double>       YearDistributionData  { get; }
        public double                      StudentYearAverage    { get; }

        public ICommand ShowDistributionCommand { get; }

        public YearState(
            int year, double yearAverage, IReadOnlyList<SubjectState> subjects,
            IReadOnlyList<double> yearDistributionData, double studentYearAverage,
            Action<DistributionState> showDistribution)
        {
            Year                    = year;
            YearAverage             = yearAverage;
            Subjects                = subjects;
            YearDistributionData    = yearDistributionData;
            StudentYearAverage      = studentYearAverage;
            ShowDistributionCommand = new RelayCommand(() =>
                showDistribution(new DistributionState($"Year {year}", yearDistributionData, studentYearAverage)));
        }
    }
}

namespace WpfGradesCenter.ViewModels
{
    /// <summary>
    /// Immutable data passed to <see cref="WpfGradesCenter.Views.DistributionWindow"/>.
    /// </summary>
    public class DistributionState
    {
        /// <summary>Window / chart title, e.g. "Mathematics" or "Year 1".</summary>
        public string Title { get; }

        /// <summary>All students' final grades for this subject / year — used for the histogram bars.</summary>
        public IReadOnlyList<double> AllGrades { get; }

        /// <summary>The current student's own final grade — drawn as a vertical marker. Null hides the marker.</summary>
        public double? StudentGrade { get; }

        public DistributionState(string title, IReadOnlyList<double> allGrades, double? studentGrade)
        {
            Title        = title;
            AllGrades    = allGrades;
            StudentGrade = studentGrade;
        }
    }
}

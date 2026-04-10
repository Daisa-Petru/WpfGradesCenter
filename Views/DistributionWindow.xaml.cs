using System.Windows;
using WpfGradesCenter.ViewModels;

namespace WpfGradesCenter.Views
{
    public partial class DistributionWindow : Window
    {
        public DistributionWindow(DistributionState state)
        {
            InitializeComponent();
            Title              = $"Distribution — {state.Title}";
            Histogram.AllGrades    = state.AllGrades;
            Histogram.StudentGrade = state.StudentGrade;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}

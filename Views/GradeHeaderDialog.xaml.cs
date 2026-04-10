using System.Globalization;
using System.Windows;
using WpfGradesCenter.ViewModels;

namespace WpfGradesCenter.Views
{
    public partial class GradeHeaderDialog : Window
    {
        public GradeHeaderData? Result { get; private set; }

        public GradeHeaderDialog(GradeHeaderData? initial)
        {
            InitializeComponent();
            Title = initial is null ? "Add Grade Column" : "Edit Grade Column";

            if (initial is not null)
            {
                DescBox.Text   = initial.Description;
                DateBox.Text   = initial.Date.ToString("yyyy-MM-dd");
                WeightBox.Text = initial.Weight.ToString("F2", CultureInfo.InvariantCulture);
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(DescBox.Text))
            { ShowError("Description cannot be empty."); return; }

            if (!DateOnly.TryParseExact(DateBox.Text.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            { ShowError("Invalid date — use yyyy-MM-dd (e.g. 2025-01-15)."); return; }

            if (!double.TryParse(WeightBox.Text, NumberStyles.Any,
                    CultureInfo.InvariantCulture, out double weight)
                || weight <= 0 || weight > 1)
            { ShowError("Weight must be a number between 0 (exclusive) and 1."); return; }

            Result       = new GradeHeaderData(date, DescBox.Text.Trim(), weight);
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e) =>
            DialogResult = false;

        private void ShowError(string msg)
        {
            ErrorText.Text       = msg;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}

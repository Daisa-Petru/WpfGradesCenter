using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using WpfGradesCenter.ViewModels;

namespace WpfGradesCenter.Views
{
    public partial class ClassTableWindow : Window
    {
        private readonly ClassTableViewModel _vm;

        public ClassTableWindow(ClassTableViewModel vm)
        {
            InitializeComponent();
            _vm = vm;

            //  Wire ViewModel events
            _vm.AddColumnRequested  += OnAddColumnRequested;
            _vm.EditColumnRequested += OnEditColumnRequested;
            _vm.ColumnsChanged      += OnColumnsChanged;

            //  Set up DataGrid
            GradesGrid.ItemsSource = _vm.Students;
            BuildColumns();

            TitleLabel.Text = _vm.Title;
            Title = $"GradesCenter — {_vm.SubjectTitle}";
        }

        //  Column building

        private void BuildColumns()
        {
            GradesGrid.Columns.Clear();

            // 1. Frozen student-name column
            GradesGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Student",
                Binding = new Binding("Name") { Mode = BindingMode.OneWay },
                IsReadOnly = true,
                Width = new DataGridLength(170),
                ElementStyle = new System.Windows.Style(typeof(TextBlock))
                {
                    Setters = {
                        new Setter(TextBlock.PaddingProperty,
                            new Thickness(10, 0, 8, 0)),
                        new Setter(TextBlock.FontWeightProperty,
                            System.Windows.FontWeights.SemiBold),
                        new Setter(TextBlock.VerticalAlignmentProperty,
                            VerticalAlignment.Center)
                    }
                }
            });

            // 2. Final grade column (read-only, amber — always first after Student)
            var amberBrush     = (SolidColorBrush)FindResource("BrushAmber");
            var amberDarkBrush = (SolidColorBrush)FindResource("BrushAmberDark");

            var finalHeaderStyle = new Style(typeof(DataGridColumnHeader),
                (Style)FindResource(typeof(DataGridColumnHeader)));
            finalHeaderStyle.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, amberBrush));
            finalHeaderStyle.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.White));
            finalHeaderStyle.Setters.Add(new Setter(DataGridColumnHeader.FontWeightProperty, FontWeights.SemiBold));
            finalHeaderStyle.Setters.Add(new Setter(DataGridColumnHeader.HorizontalContentAlignmentProperty,
                HorizontalAlignment.Center));

            GradesGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Final",
                Binding = new Binding("FinalGradeText") { Mode = BindingMode.OneWay },
                IsReadOnly = true,
                Width = new DataGridLength(70),
                HeaderStyle = finalHeaderStyle,
                ElementStyle = new Style(typeof(TextBlock))
                {
                    Setters = {
                        new Setter(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center),
                        new Setter(TextBlock.VerticalAlignmentProperty,   VerticalAlignment.Center),
                        new Setter(TextBlock.FontWeightProperty,          FontWeights.SemiBold),
                        new Setter(TextBlock.ForegroundProperty,          amberDarkBrush)
                    }
                }
            });

            // 3. One editable column per grade header
            var headerTemplate = (DataTemplate)FindResource("GradeColHeaderTemplate");

            for (int i = 0; i < _vm.Headers.Count; i++)
            {
                var gradeCol = new DataGridTextColumn
                {
                    Header = _vm.Headers[i],
                    HeaderTemplate = headerTemplate,
                    Binding = new Binding($"[{i}].Text"),
                    Width = new DataGridLength(110),
                    ElementStyle = new System.Windows.Style(typeof(TextBlock))
                    {
                        Setters = {
                            new Setter(TextBlock.HorizontalAlignmentProperty,
                                HorizontalAlignment.Center),
                            new Setter(TextBlock.VerticalAlignmentProperty,
                                VerticalAlignment.Center)
                        }
                    }
                };
                GradesGrid.Columns.Add(gradeCol);
            }

            GradesGrid.FrozenColumnCount = 2;
        }

        //  CellEditEnding: validate + commit

        private async void GradesGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (e.EditAction != DataGridEditAction.Commit) return;
            if (e.EditingElement is not TextBox tb) return;

            int colIndex = e.Column.DisplayIndex - 2;  // -2 accounts for frozen Student + Final columns
            if (colIndex < 0) return;                  // Student or Final col — both are read-only

            var row  = (StudentGradeRow)e.Row.Item;
            var cell = row[colIndex];
            if (cell is null) { e.Cancel = true; return; }

            string input = tb.Text.Trim();
            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double val)
                && val >= 0 && val <= 10)
            {
                await _vm.CommitGradeAsync(cell.GradeId, val);
                cell.Text = val.ToString("F2");
                tb.Text = cell.Text;  // normalise display (e.g. "7" → "7.00")
            }
            else
            {
                tb.Text = cell.Text;  // revert to last valid value
                e.Cancel = true;
            }
        }

        //  Button handlers

        private async void DistributionButton_Click(object sender, RoutedEventArgs e)
        {
            var state = await _vm.GetDistributionStateAsync();
            var win   = new DistributionWindow(state) { Owner = this };
            win.ShowDialog();
        }

        private void AddColumnButton_Click(object sender, RoutedEventArgs e) =>
            OnAddColumnRequested();

        //  Column add / edit

        private async void OnAddColumnRequested()
        {
            var dlg = new GradeHeaderDialog(null) { Owner = this };
            if (dlg.ShowDialog() == true && dlg.Result is not null)
                await _vm.ApplyNewColumnAsync(dlg.Result);
        }

        private async void OnEditColumnRequested(ColumnHeaderState header)
        {
            var current = new GradeHeaderData(header.Date, header.Description, header.Weight);
            var dlg     = new GradeHeaderDialog(current) { Owner = this };
            if (dlg.ShowDialog() == true && dlg.Result is not null)
                await _vm.ApplyColumnEditAsync(header, dlg.Result);
        }

        //  ColumnsChanged: defer BuildColumns to next Dispatcher frame

        private void OnColumnsChanged() =>
            Dispatcher.InvokeAsync(BuildColumns);

        //  Cleanup

        protected override void OnClosed(EventArgs e)
        {
            _vm.AddColumnRequested  -= OnAddColumnRequested;
            _vm.EditColumnRequested -= OnEditColumnRequested;
            _vm.ColumnsChanged      -= OnColumnsChanged;
            base.OnClosed(e);
        }
    }
}

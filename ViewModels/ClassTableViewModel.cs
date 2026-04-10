using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WpfGradesCenter.Models;

namespace WpfGradesCenter.ViewModels
{
    //  One clickable column header 

    public class ColumnHeaderState : INotifyPropertyChanged
    {
        private DateOnly _date;
        private string _description;
        private double _weight;

        public DateOnly Date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayLine2)); }
        }
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayLine1)); OnPropertyChanged(nameof(DisplayLine2)); }
        }
        public double Weight
        {
            get => _weight;
            set { _weight = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayLine2)); }
        }

        public string DisplayLine1 => Description;
        public string DisplayLine2 => $"{Date:dd MMM}  ·  {Weight * 100:F0}%";

        public ICommand EditCommand { get; }

        public ColumnHeaderState(DateOnly date, string description, double weight,
            Action<ColumnHeaderState> onEdit)
        {
            _date = date;
            _description = description;
            _weight = weight;
            EditCommand = new RelayCommand(() => onEdit(this));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? n = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    //  One editable grade cell ─

    public class GradeCell
    {
        public int GradeId { get; }
        public string Text { get; set; }   // displayed and written-back by the DataGrid binding

        public GradeCell(int gradeId, double value)
        {
            GradeId = gradeId;
            Text = value.ToString("F2");
        }
    }

    //  One student row in the class table 

    public class StudentGradeRow : INotifyPropertyChanged
    {
        public string StudentEmail { get; }
        public string Name { get; }

        private readonly List<GradeCell> _cells;
        private readonly IReadOnlyList<ColumnHeaderState> _headers;

        /// <summary>Returns the grade cell at column index <paramref name="i"/>.</summary>
        public GradeCell? this[int i] => i >= 0 && i < _cells.Count ? _cells[i] : null;

        /// <summary>
        /// Weighted sum of all partial grades, clamped to 10 and rounded to the nearest integer.
        /// Used by the read-only Final column in the DataGrid.
        /// </summary>
        public string FinalGradeText
        {
            get
            {
                double sum = 0;
                int count = Math.Min(_cells.Count, _headers.Count);
                for (int i = 0; i < count; i++)
                    if (double.TryParse(_cells[i].Text, NumberStyles.Any,
                            CultureInfo.InvariantCulture, out double g))
                        sum += g * _headers[i].Weight;

                return ((int)Math.Round(Math.Min(10.0, sum))).ToString();
            }
        }

        public StudentGradeRow(string email, string name, List<GradeCell> cells,
            IReadOnlyList<ColumnHeaderState> headers)
        {
            StudentEmail = email;
            Name = name;
            _cells = cells;
            _headers = headers;
        }

        public void AddCell(GradeCell cell) => _cells.Add(cell);

        /// <summary>Call after a grade is committed so the Final column refreshes.</summary>
        public void NotifyFinalGradeChanged() => OnPropertyChanged(nameof(FinalGradeText));

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? n = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    //  Class table ViewModel ─

    public class ClassTableViewModel
    {
        private readonly Subject _subject;

        public Guid SubjectId { get; }
        public string SubjectTitle { get; }
        public string TeacherEmail { get; }
        public string Title => $"{SubjectTitle}  —  {Students.Count} students";

        public ObservableCollection<ColumnHeaderState> Headers { get; }
        public IReadOnlyList<StudentGradeRow> Students { get; }

        public ICommand AddColumnCommand { get; }

        //  Events (View subscribes) 
        public event Action<ColumnHeaderState>? EditColumnRequested;
        public event Action? AddColumnRequested;
        public event Action? ColumnsChanged;

        public ClassTableViewModel(Subject subject, string teacherEmail)
        {
            _subject = subject;
            SubjectId = subject.Id;
            SubjectTitle = subject.Title;
            TeacherEmail = teacherEmail;

            //  Build column headers from existing grade data ─
            var allEntries = UserSession.GradeRepository.GetPartialGradesBySubject(SubjectId);

            var headerGroups = allEntries
                .GroupBy(e => (e.Date, e.Description, e.Weight))
                .OrderBy(g => g.Key.Date)
                .ToList();

            Headers = new ObservableCollection<ColumnHeaderState>(
                headerGroups.Select(g =>
                    new ColumnHeaderState(g.Key.Date, g.Key.Description, g.Key.Weight, OnEditRequested)));

            //  Build student rows 
            var studentEmails = UserSession.UserRepository.GetStudentEmailsBySubject(SubjectId);
            Students = studentEmails
                .Select(e => UserSession.UserRepository.GetUserByEmail(e))
                .OfType<Student>()
                .OrderBy(s => s.Name)
                .Select(student =>
                {
                    var cells = Headers.Select((header, _) =>
                    {
                        var entry = allEntries.FirstOrDefault(e =>
                            string.Equals(e.StudentEmail, student.Email, StringComparison.OrdinalIgnoreCase) &&
                            e.Date == header.Date &&
                            string.Equals(e.Description, header.Description, StringComparison.OrdinalIgnoreCase) &&
                            Math.Abs(e.Weight - header.Weight) < 1e-9);

                        // Always create a non-null GradeCell (fall back to 0 if somehow missing)
                        return entry is not null
                            ? new GradeCell(entry.Id, entry.Grade)
                            : new GradeCell(-1, 0.0);
                    }).ToList();

                    return new StudentGradeRow(student.Email, student.Name, cells, Headers);
                })
                .ToList();

            AddColumnCommand = new RelayCommand(() => AddColumnRequested?.Invoke());
        }

        //  Repository operations ─

        public void CommitGrade(int gradeId, double newValue)
        {
            if (gradeId < 0) return;   // placeholder cell (no real entry)
            var entry = UserSession.GradeRepository.GetGradeById(gradeId);
            if (entry is null) return;
            UserSession.GradeRepository.UpdateGradeEntry(entry.WithGrade(newValue));

            // Keep the in-memory cell text consistent, then refresh the Final column
            foreach (var row in Students)
                for (int i = 0; i < Headers.Count; i++)
                {
                    var cell = row[i];
                    if (cell?.GradeId == gradeId)
                    {
                        cell.Text = newValue.ToString("F2");
                        row.NotifyFinalGradeChanged();
                        return;
                    }
                }
        }

        /// <summary>
        /// Edits an existing column header in-place.
        /// Uses INPC on <see cref="ColumnHeaderState"/> 
        /// </summary>
        public void ApplyColumnEdit(ColumnHeaderState header, GradeHeaderData newData)
        {
            var entries = UserSession.GradeRepository.GetGradesByHeader(
                SubjectId, header.Date, header.Description, header.Weight);

            foreach (var e in entries)
                UserSession.GradeRepository.UpdateGradeEntry(
                    e.WithHeader(newData.Date, newData.Description, newData.Weight));

            // Mutate in-place
            header.Date = newData.Date;
            header.Description = newData.Description;
            header.Weight = newData.Weight;
        }

        /// <summary>
        /// Adds a new grade column.  Creates repository entries for every student,
        /// appends a cell to every row, then fires <see cref="ColumnsChanged"/> so
        /// the View can rebuild its DataGrid columns.
        /// </summary>
        public void ApplyNewColumn(GradeHeaderData data)
        {
            var studentEmails = UserSession.UserRepository.GetStudentEmailsBySubject(SubjectId);

            // Insert grade entries and collect new GradeCells in student-name order
            // (must match the order of Students so indices stay aligned)
            var cellsByEmail = new Dictionary<string, GradeCell>(StringComparer.OrdinalIgnoreCase);
            foreach (var email in studentEmails)
            {
                var entry = new GradeEntry(0, email, TeacherEmail, _subject, 0.0,
                    data.Date, data.Description, data.Weight);
                var inserted = UserSession.GradeRepository.InsertGradeEntry(entry);
                cellsByEmail[email] = new GradeCell(inserted.Id, 0.0);
            }

            foreach (var row in Students)
            {
                if (cellsByEmail.TryGetValue(row.StudentEmail, out var cell))
                    row.AddCell(cell);
            }

            Headers.Add(new ColumnHeaderState(data.Date, data.Description, data.Weight, OnEditRequested));
            ColumnsChanged?.Invoke();
        }

        public DistributionState GetDistributionState()
        {
            var allFinals = UserSession.GradeRepository.GetFinalGradesBySubject(SubjectId);
            return new DistributionState(SubjectTitle, allFinals, null);
        }

        private void OnEditRequested(ColumnHeaderState header) =>
            EditColumnRequested?.Invoke(header);
    }
}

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

    //  One editable grade cell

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

    //  Class table ViewModel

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

        private ClassTableViewModel(Subject subject, string teacherEmail,
            IReadOnlyList<GradeEntry> allEntries, IReadOnlyList<Student> students)
        {
            _subject     = subject;
            SubjectId    = subject.Id;
            SubjectTitle = subject.Title;
            TeacherEmail = teacherEmail;

            var headerGroups = allEntries
                .GroupBy(e => (e.Date, e.Description, e.Weight))
                .OrderBy(g => g.Key.Date)
                .ToList();

            Headers = new ObservableCollection<ColumnHeaderState>(
                headerGroups.Select(g =>
                    new ColumnHeaderState(g.Key.Date, g.Key.Description, g.Key.Weight, OnEditRequested)));

            Students = students
                .Select(student =>
                {
                    var cells = Headers.Select((header, _) =>
                    {
                        var entry = allEntries.FirstOrDefault(e =>
                            string.Equals(e.StudentEmail, student.Email, StringComparison.OrdinalIgnoreCase) &&
                            e.Date == header.Date &&
                            string.Equals(e.Description, header.Description, StringComparison.OrdinalIgnoreCase) &&
                            Math.Abs(e.Weight - header.Weight) < 1e-9);

                        return entry is not null
                            ? new GradeCell(entry.Id, entry.Grade)
                            : new GradeCell(-1, 0.0);
                    }).ToList();

                    return new StudentGradeRow(student.Email, student.Name, cells, Headers);
                })
                .ToList();

            AddColumnCommand = new RelayCommand(() => AddColumnRequested?.Invoke());
        }

        public static async Task<ClassTableViewModel> CreateAsync(Subject subject, string teacherEmail)
        {
            var allEntries    = await UserSession.GradeRepository.GetPartialGradesBySubject(subject.Id);
            var studentEmails = await UserSession.UserRepository.GetStudentEmailsBySubject(subject.Id);
            var resolved      = await Task.WhenAll(
                studentEmails.Select(e => UserSession.UserRepository.GetUserByEmail(e)));
            var students      = resolved.OfType<Student>().OrderBy(s => s.Name).ToList();
            return new ClassTableViewModel(subject, teacherEmail, allEntries, students);
        }

        //  Repository operations

        public async Task CommitGradeAsync(int gradeId, double newValue)
        {
            if (gradeId < 0) return;
            var entry = await UserSession.GradeRepository.GetGradeById(gradeId);
            if (entry is null) return;
            await UserSession.GradeRepository.UpdateGradeEntry(entry.WithGrade(newValue));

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

        public async Task ApplyColumnEditAsync(ColumnHeaderState header, GradeHeaderData newData)
        {
            var entries = await UserSession.GradeRepository.GetGradesByHeader(
                SubjectId, header.Date, header.Description, header.Weight);

            foreach (var e in entries)
                await UserSession.GradeRepository.UpdateGradeEntry(
                    e.WithHeader(newData.Date, newData.Description, newData.Weight));

            header.Date        = newData.Date;
            header.Description = newData.Description;
            header.Weight      = newData.Weight;
        }

        public async Task ApplyNewColumnAsync(GradeHeaderData data)
        {
            var cellsByEmail = new Dictionary<string, GradeCell>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in Students)
            {
                var entry    = new GradeEntry(0, row.StudentEmail, TeacherEmail, _subject, 0.0,
                                   data.Date, data.Description, data.Weight);
                var inserted = await UserSession.GradeRepository.InsertGradeEntry(entry);
                cellsByEmail[row.StudentEmail] = new GradeCell(inserted.Id, 0.0);
            }

            foreach (var row in Students)
                if (cellsByEmail.TryGetValue(row.StudentEmail, out var cell))
                    row.AddCell(cell);

            Headers.Add(new ColumnHeaderState(data.Date, data.Description, data.Weight, OnEditRequested));
            ColumnsChanged?.Invoke();
        }

        public async Task<DistributionState> GetDistributionStateAsync()
        {
            var allFinals = await UserSession.GradeRepository.GetFinalGradesBySubject(SubjectId);
            return new DistributionState(SubjectTitle, allFinals, null);
        }

        private void OnEditRequested(ColumnHeaderState header) =>
            EditColumnRequested?.Invoke(header);
    }
}

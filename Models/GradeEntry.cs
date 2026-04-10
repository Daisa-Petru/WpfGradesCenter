namespace WpfGradesCenter.Models
{
    public class GradeEntry
    {
        public int Id { get; }
        public string StudentEmail { get; }
        public string TeacherEmail { get; }
        public Subject Subject { get; }
        public double Grade { get; }
        public DateOnly Date { get; }
        public string Description { get; }
        public double Weight { get; }

        public GradeEntry(
            int id,
            string studentEmail,
            string teacherEmail,
            Subject subject,
            double grade,
            DateOnly date,
            string description,
            double weight)
        {
            Id           = id;
            StudentEmail = studentEmail;
            TeacherEmail = teacherEmail;
            Subject      = subject;
            Grade        = grade;
            Date         = date;
            Description  = description;
            Weight       = weight;
        }

        public GradeEntry WithGrade(double newGrade) =>
            new(Id, StudentEmail, TeacherEmail, Subject, newGrade, Date, Description, Weight);

        public GradeEntry WithHeader(DateOnly newDate, string newDescription, double newWeight) =>
            new(Id, StudentEmail, TeacherEmail, Subject, Grade, newDate, newDescription, newWeight);
    }
}

namespace WpfGradesCenter.Models
{
    public abstract class User
    {
        public string Name { get; }
        public DateOnly BirthDate { get; }
        public string Email { get; }
        public string Password { get; }
        public IReadOnlyList<Subject> Subjects { get; }

        protected User(string name, DateOnly birthDate, string email, string password, IReadOnlyList<Subject> subjects)
        {
            Name      = name;
            BirthDate = birthDate;
            Email     = email;
            Password  = password;
            Subjects  = subjects;
        }
    }

    public class Student : User
    {
        /// <summary>Group identifier, e.g. "30311". Year is derived from the last digit.</summary>
        public string Group { get; }

        public Student(string name, DateOnly birthDate, string email, string password, string group, IReadOnlyList<Subject> subjects)
            : base(name, birthDate, email, password, subjects)
        {
            Group = group;
        }
    }

    public class Teacher : User
    {
        public Teacher(string name, DateOnly birthDate, string email, string password, IReadOnlyList<Subject> subjects)
            : base(name, birthDate, email, password, subjects)
        {
        }
    }
}

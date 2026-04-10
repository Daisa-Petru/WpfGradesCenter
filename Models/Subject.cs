namespace WpfGradesCenter.Models
{
    public class Subject
    {
        public Guid Id { get; }
        public string Title { get; }
        public int Credits { get; }
        public int Year { get; }

        public Subject(Guid id, string title, int credits, int year)
        {
            Id = id;
            Title = title;
            Credits = credits;
            Year = year;
        }

        // Pre-defined subjects (fixed IDs for referential integrity)
        public static readonly Subject Math        = new(new Guid("00000000-0000-0000-0000-000000000001"), "Mathematics",   5, 1);
        public static readonly Subject Programming = new(new Guid("00000000-0000-0000-0000-000000000002"), "Programming",   6, 1);
        public static readonly Subject Physics     = new(new Guid("00000000-0000-0000-0000-000000000003"), "Physics",       4, 1);
        public static readonly Subject Chemistry   = new(new Guid("00000000-0000-0000-0000-000000000004"), "Chemistry",     5, 1);
    }
}

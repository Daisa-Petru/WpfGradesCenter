using WpfGradesCenter.Models;
using WpfGradesCenter.Repositories;

namespace WpfGradesCenter.Data
{
    /// <summary>
    /// Generates a fully-seeded in-memory repository:
    ///   - 2 teachers
    ///   - 90 students (group 30311)
    ///   - 3 grade occasions per subject × 3 subjects = 9 columns × 90 students = 810 grade entries
    /// </summary>
    public static class DataSeeder
    {
        private static readonly string[] FirstNames =
        [
            "Alexandru", "Andrei", "Bogdan", "Catalin", "Cristian",
            "Daniel", "David", "Eduard", "Florin", "Gabriel",
            "George", "Gheorghe", "Horia", "Iacob", "Ioan",
            "Ionut", "Iulian", "Marius", "Mihai", "Mircea",
            "Nicolae", "Octavian", "Paul", "Petru", "Radu",
            "Razvan", "Robert", "Sebastian", "Silviu", "Stefan",
            "Tudor", "Valentin", "Victor", "Vlad", "Alin",
            "Ana", "Bianca", "Carmen", "Claudia", "Cosmina",
            "Diana", "Elena", "Gabriela", "Ioana", "Laura",
            "Larisa", "Luminita", "Maria", "Monica", "Nicoleta"
        ];

        private static readonly string[] LastNames =
        [
            "Pop", "Popa", "Popescu", "Ion", "Ionescu",
            "Constantin", "Gheorghe", "Stan", "Stoica", "Dumitrescu",
            "Dumitru", "Radu", "Rusu", "Munteanu", "Marinescu",
            "Moldovan", "Oprea", "Nistor", "Matei", "Tudor",
            "Mihai", "Mihalache", "Serban", "Vlad", "Petrescu",
            "Dinu", "Florea", "Vasile", "Barbu", "Costin"
        ];

        public static (InMemoryRepository repo, string[] sampleStudentEmails) CreateRepository()
        {
            var random = new Random(42); // Fixed seed for reproducibility

            //  Subjects 
            var studentSubjects = new[] { Subject.Math, Subject.Programming, Subject.Physics };

            //  Teachers ─
            var danPopa = new Teacher(
                "Dan Popa",
                new DateOnly(1975, 3, 12),
                "dan.popa@uni.ro",
                "tpass",
                [Subject.Math]);

            var mariaStanescu = new Teacher(
                "Maria Stanescu",
                new DateOnly(1980, 7, 22),
                "maria.stanescu@uni.ro",
                "tpass",
                [Subject.Programming, Subject.Physics]);

            //  Students ─
            var students = new List<Student>(90);
            var usedEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < 90; i++)
            {
                string firstName = FirstNames[i % FirstNames.Length];
                string lastName  = LastNames[i % LastNames.Length];

                // Ensure unique emails by appending a counter when needed
                string baseEmail = $"{Normalize(firstName)}.{Normalize(lastName)}@uni.ro";
                string email     = baseEmail;
                int    suffix    = 2;
                while (!usedEmails.Add(email))
                    email = $"{Normalize(firstName)}.{Normalize(lastName)}{suffix++}@uni.ro";

                var birthYear = 2002 + (i % 3);
                students.Add(new Student(
                    $"{firstName} {lastName}",
                    new DateOnly(birthYear, (i % 12) + 1, (i % 28) + 1),
                    email,
                    "pass",
                    "30311",
                    studentSubjects));
            }

            //  Grade occasions ─
            // (description, weight, date) per subject
            var occasions = new (string Description, double Weight, DateOnly Date)[]
            {
                ("Activity",   0.2, new DateOnly(2024, 10, 15)),
                ("Lab Exam",   0.3, new DateOnly(2024, 11, 20)),
                ("Final Exam", 0.5, new DateOnly(2025,  1, 22)),
            };

            var teacherBySubject = new Dictionary<Guid, string>
            {
                [Subject.Math.Id]        = danPopa.Email,
                [Subject.Programming.Id] = mariaStanescu.Email,
                [Subject.Physics.Id]     = mariaStanescu.Email,
            };

            //  Generate grades ─
            var grades = new List<GradeEntry>(90 * studentSubjects.Length * occasions.Length);
            int id = 1;

            foreach (var student in students)
            {
                // Each student has an innate ability drawn from N(7.0, 1.4)
                double ability = Clamp(NextGaussian(random, 7.0, 1.4), 1.0, 10.0);

                foreach (var subject in studentSubjects)
                {
                    foreach (var (description, weight, date) in occasions)
                    {
                        double gradeValue = Clamp(NextGaussian(random, ability, 0.9), 1.0, 10.0);
                        gradeValue = Math.Round(gradeValue * 100) / 100; // 2 decimal places

                        grades.Add(new GradeEntry(
                            id++,
                            student.Email,
                            teacherBySubject[subject.Id],
                            subject,
                            gradeValue,
                            date,
                            description,
                            weight));
                    }
                }
            }

            var allUsers = new List<User> { danPopa, mariaStanescu };
            allUsers.AddRange(students);

            var sampleEmails = students.Take(5).Select(s => s.Email).ToArray();
            var repo = new InMemoryRepository(allUsers, grades);

            return (repo, sampleEmails);
        }

        //  Helpers ─

        private static double NextGaussian(Random rng, double mean, double stdDev)
        {
            // Box-Muller transform
            double u1 = 1.0 - rng.NextDouble();
            double u2 = 1.0 - rng.NextDouble();
            double z  = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
            return mean + z * stdDev;
        }

        private static double Clamp(double value, double min, double max) =>
            Math.Max(min, Math.Min(max, value));

        private static string Normalize(string name) =>
            name.ToLowerInvariant()
                .Replace('ă', 'a').Replace('â', 'a').Replace('î', 'i')
                .Replace('ș', 's').Replace('ț', 't')
                .Replace(' ', '.');
    }
}

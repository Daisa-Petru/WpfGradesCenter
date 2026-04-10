using WpfGradesCenter.Models;
using WpfGradesCenter.Repositories;

namespace WpfGradesCenter
{
    /// <summary>
    /// Application-level singleton holding the current session and shared repositories.
    /// Initialized once at startup via <see cref="Initialize"/>.
    /// </summary>
    public static class UserSession
    {
        public static IUserRepository UserRepository { get; private set; } = null!;
        public static IGradeRepository GradeRepository { get; private set; } = null!;

        public static User? CurrentUser { get; private set; }

        public static void Initialize(IUserRepository userRepo, IGradeRepository gradeRepo)
        {
            UserRepository  = userRepo;
            GradeRepository = gradeRepo;
        }

        public static void Login(User user) => CurrentUser = user;

        public static void Logout() => CurrentUser = null;
    }
}

using WpfGradesCenter.Models;

namespace WpfGradesCenter.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmail(string email);
        Task<IReadOnlyList<string>> GetStudentEmailsBySubject(Guid subjectId);
    }
}

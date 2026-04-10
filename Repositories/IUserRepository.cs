using WpfGradesCenter.Models;

namespace WpfGradesCenter.Repositories
{
    public interface IUserRepository
    {
        User? GetUserByEmail(string email);
        IReadOnlyList<string> GetStudentEmailsBySubject(Guid subjectId);
    }
}

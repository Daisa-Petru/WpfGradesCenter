using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using WpfGradesCenter.Infrastructure;
using WpfGradesCenter.Models;

namespace WpfGradesCenter.Repositories
{
    public class HttpUserRepository(HttpClient client) : IUserRepository
    {
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public async Task<User?> GetUserByEmail(string email)
        {
            var response = await client.GetAsync(
                $"api/users/{Uri.EscapeDataString(email)}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            response.EnsureSuccessStatusCode();
            var dto = await response.Content.ReadFromJsonAsync<UserDto>(JsonOpts);
            return dto is null ? null : ApiDtoMapper.ToUser(dto);
        }

        public async Task<IReadOnlyList<string>> GetStudentEmailsBySubject(Guid subjectId)
        {
            var emails = await client.GetFromJsonAsync<string[]>(
                $"api/users/by-subject/{subjectId}", JsonOpts) ?? [];
            return emails;
        }
    }
}

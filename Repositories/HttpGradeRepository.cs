using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using WpfGradesCenter.Infrastructure;
using WpfGradesCenter.Models;

namespace WpfGradesCenter.Repositories
{
    public class HttpGradeRepository(HttpClient client) : IGradeRepository
    {
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public async Task<GradeEntry?> GetGradeById(int id)
        {
            var response = await client.GetAsync($"api/grades/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            response.EnsureSuccessStatusCode();
            var dto = await response.Content.ReadFromJsonAsync<GradeEntryDto>(JsonOpts);
            return dto is null ? null : ApiDtoMapper.ToGradeEntry(dto);
        }

        public async Task<IReadOnlyList<GradeEntry>> GetGradesByStudent(string studentEmail)
        {
            var dtos = await client.GetFromJsonAsync<GradeEntryDto[]>(
                $"api/grades/by-student/{Uri.EscapeDataString(studentEmail)}", JsonOpts) ?? [];
            return dtos.Select(ApiDtoMapper.ToGradeEntry).ToList();
        }

        public async Task<GradeEntry> InsertGradeEntry(GradeEntry grade)
        {
            var response = await client.PostAsJsonAsync("api/grades", ApiDtoMapper.ToWriteDto(grade), JsonOpts);
            response.EnsureSuccessStatusCode();
            var dto = await response.Content.ReadFromJsonAsync<GradeEntryDto>(JsonOpts);
            return ApiDtoMapper.ToGradeEntry(dto!);
        }

        public async Task<bool> UpdateGradeEntry(GradeEntry grade)
        {
            var response = await client.PutAsJsonAsync(
                $"api/grades/{grade.Id}", ApiDtoMapper.ToWriteDto(grade), JsonOpts);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteGradeEntry(int gradeId)
        {
            var response = await client.DeleteAsync($"api/grades/{gradeId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<IReadOnlyList<double>> GetFinalGradesBySubject(Guid subjectId)
        {
            var values = await client.GetFromJsonAsync<double[]>(
                $"api/grades/finals/by-subject/{subjectId}", JsonOpts) ?? [];
            return values;
        }

        public async Task<IReadOnlyList<GradeEntry>> GetPartialGradesBySubject(Guid subjectId)
        {
            var dtos = await client.GetFromJsonAsync<GradeEntryDto[]>(
                $"api/grades/partial/by-subject/{subjectId}", JsonOpts) ?? [];
            return dtos.Select(ApiDtoMapper.ToGradeEntry).ToList();
        }

        public async Task<IReadOnlyList<GradeEntry>> GetGradesByHeader(
            Guid subjectId, DateOnly date, string description, double weight)
        {
            string url = $"api/grades/by-header" +
                         $"?subjectId={subjectId}" +
                         $"&date={date:yyyy-MM-dd}" +
                         $"&description={Uri.EscapeDataString(description)}" +
                         $"&weight={weight.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
            var dtos = await client.GetFromJsonAsync<GradeEntryDto[]>(url, JsonOpts) ?? [];
            return dtos.Select(ApiDtoMapper.ToGradeEntry).ToList();
        }

        public async Task<IReadOnlyList<double>> GetFinalYearGradesByGroupPrefix(
            string groupPrefix, IReadOnlyList<Subject> subjects)
        {
            var subjectParams = string.Join("&", subjects.Select(s => $"subjectIds={s.Id}"));
            string url = $"api/grades/finals/by-year" +
                         $"?groupPrefix={Uri.EscapeDataString(groupPrefix)}&{subjectParams}";
            var values = await client.GetFromJsonAsync<double[]>(url, JsonOpts) ?? [];
            return values;
        }
    }
}

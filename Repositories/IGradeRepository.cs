using WpfGradesCenter.Models;

namespace WpfGradesCenter.Repositories
{
    public interface IGradeRepository
    {
        Task<GradeEntry?> GetGradeById(int id);
        Task<IReadOnlyList<GradeEntry>> GetGradesByStudent(string studentEmail);
        Task<GradeEntry> InsertGradeEntry(GradeEntry grade);          // Returns copy with assigned Id
        Task<bool> UpdateGradeEntry(GradeEntry grade);
        Task<bool> DeleteGradeEntry(int gradeId);

        /// <summary>Computes weighted final grade per student for a subject. Returns one value per student.</summary>
        Task<IReadOnlyList<double>> GetFinalGradesBySubject(Guid subjectId);

        /// <summary>All partial grade entries for a subject.</summary>
        Task<IReadOnlyList<GradeEntry>> GetPartialGradesBySubject(Guid subjectId);

        /// <summary>All grade entries belonging to one grade occasion (same subject + date + description + weight).</summary>
        Task<IReadOnlyList<GradeEntry>> GetGradesByHeader(Guid subjectId, DateOnly date, string description, double weight);

        /// <summary>
        /// Computes credit-weighted year final for every student whose group starts with
        /// <paramref name="groupPrefix"/>. Returns one value per student.
        /// </summary>
        Task<IReadOnlyList<double>> GetFinalYearGradesByGroupPrefix(string groupPrefix, IReadOnlyList<Subject> subjects);
    }
}

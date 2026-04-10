using WpfGradesCenter.Models;

namespace WpfGradesCenter.Repositories
{
    public interface IGradeRepository
    {
        GradeEntry? GetGradeById(int id);
        IReadOnlyList<GradeEntry> GetGradesByStudent(string studentEmail);
        GradeEntry InsertGradeEntry(GradeEntry grade);          // Returns copy with assigned Id
        bool UpdateGradeEntry(GradeEntry grade);
        bool DeleteGradeEntry(int gradeId);

        /// <summary>Computes weighted final grade per student for a subject. Returns one value per student.</summary>
        IReadOnlyList<double> GetFinalGradesBySubject(Guid subjectId);

        /// <summary>All partial grade entries for a subject.</summary>
        IReadOnlyList<GradeEntry> GetPartialGradesBySubject(Guid subjectId);

        /// <summary>All grade entries belonging to one grade occasion (same subject + date + description + weight).</summary>
        IReadOnlyList<GradeEntry> GetGradesByHeader(Guid subjectId, DateOnly date, string description, double weight);

        /// <summary>
        /// Computes credit-weighted year final for every student whose group starts with
        /// <paramref name="groupPrefix"/>. Returns one value per student.
        /// </summary>
        IReadOnlyList<double> GetFinalYearGradesByGroupPrefix(string groupPrefix, IReadOnlyList<Subject> subjects);
    }
}

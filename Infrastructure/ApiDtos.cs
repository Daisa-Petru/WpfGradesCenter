// Internal deserialization shapes - mirror the GradesCenterApi DTO types by JSON field name.
namespace WpfGradesCenter.Infrastructure
{
    internal record SubjectDto(Guid Id, string Title, int Credits, int Year);

    internal record GradeEntryDto(
        int        Id,
        string     StudentEmail,
        string     TeacherEmail,
        SubjectDto Subject,
        double     Grade,
        DateOnly   Date,
        string     Description,
        double     Weight);

    internal record UserDto(
        string     Role,
        string     Name,
        string     Email,
        DateOnly   BirthDate,
        string     Password,
        string?    Group,
        SubjectDto[] Subjects);

    internal record GradeEntryWriteDto(
        string   StudentEmail,
        string   TeacherEmail,
        Guid     SubjectId,
        double   Grade,
        DateOnly Date,
        string   Description,
        double   Weight);
}

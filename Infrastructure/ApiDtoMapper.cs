using WpfGradesCenter.Models;

namespace WpfGradesCenter.Infrastructure
{
    internal static class ApiDtoMapper
    {
        internal static GradeEntry ToGradeEntry(GradeEntryDto dto) => new(
            dto.Id,
            dto.StudentEmail,
            dto.TeacherEmail,
            SubjectById(dto.Subject.Id),
            dto.Grade,
            dto.Date,
            dto.Description,
            dto.Weight);

        internal static User ToUser(UserDto dto)
        {
            var subjects = dto.Subjects.Select(s => SubjectById(s.Id)).ToList();
            return dto.Role switch
            {
                "Student" => new Student(dto.Name, dto.BirthDate, dto.Email, dto.Password, dto.Group!, subjects),
                "Teacher" => new Teacher(dto.Name, dto.BirthDate, dto.Email, dto.Password, subjects),
                _         => throw new InvalidOperationException($"Unknown role: {dto.Role}")
            };
        }

        internal static GradeEntryWriteDto ToWriteDto(GradeEntry g) => new(
            g.StudentEmail,
            g.TeacherEmail,
            g.Subject.Id,
            g.Grade,
            g.Date,
            g.Description,
            g.Weight);

        private static Subject SubjectById(Guid id)
        {
            if (id == Subject.Math.Id)        return Subject.Math;
            if (id == Subject.Programming.Id) return Subject.Programming;
            if (id == Subject.Physics.Id)     return Subject.Physics;
            if (id == Subject.Chemistry.Id)   return Subject.Chemistry;
            throw new InvalidOperationException($"Unknown subject id: {id}");
        }
    }
}

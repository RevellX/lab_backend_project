using CoreApp.Dto;
using CoreApp.Entities;

namespace AppCore.Dto;

public sealed record GradeDto
{
    public Guid Id { get; set; }
    public Student Student { get; set; }
    public Course Course { get; set; }
    public DateTime Date { get; set; }
    public GradeType GradeType { get; set; }
    public Lecturer? Lecturer { get; set; }
    public AcademicYear? AcademicYear { get; set; }
    public GradeValue GradeValue { get; set; }

    public static GradeDto FromEntity(Grade grade)
    {
        return new GradeDto()
        {
            Id = grade.Id,
            Student = grade.Student,
            Course = grade.Course,
            Date = grade.Date,
            GradeType = grade.GradeType,
            Lecturer = grade.Lecturer,
            AcademicYear = grade.AcademicYear,
            GradeValue = grade.GradeValue
        }; 
    }
}

public sealed record GradeUpdateDto
{
    public DateTime Date { get; init; }
    public string GradeType { get; init; } = string.Empty;
    public GradeValue GradeValue { get; init; }
}

public sealed record GradeCreateForStudentDto
{
    public Guid CourseId { get; init; }
    public DateTime Date { get; init; }
    public string GradeType { get; init; } = string.Empty;
    public Guid? LecturerId { get; init; }
    public Guid? AcademicYearId { get; init; }
    public GradeValue GradeValue { get; init; }

    public static Grade ToEntity(Guid studentId, GradeCreateForStudentDto grade)
    {
        return new Grade()
        {
            StudentId = studentId,
            CourseId = grade.CourseId,
            Date = grade.Date,
            GradeType = Enum.Parse<GradeType>(grade.GradeType, ignoreCase: true),
            LecturerId = grade.LecturerId,
            AcademicYearId = grade.AcademicYearId,
            GradeValue = grade.GradeValue
        };
    }
}

public sealed record GradeCreateDto
{
    public Guid StudentId { get; init; }
    public Guid CourseId { get; init; }
    public DateTime Date { get; init; }
    public string GradeType { get; init; } = string.Empty;
    public Guid? LecturerId { get; init; }
    public Guid? AcademicYearId { get; init; }
    public GradeValue GradeValue { get; init; }

    public static Grade ToEntity(GradeCreateDto grade)
    {
        return new Grade()
        {
            StudentId = grade.StudentId,
            CourseId = grade.CourseId,
            Date = grade.Date,
            GradeType = Enum.Parse<GradeType>(grade.GradeType, ignoreCase: true),
            LecturerId = grade.LecturerId,
            AcademicYearId = grade.AcademicYearId,
            GradeValue = grade.GradeValue
        };
    }
}

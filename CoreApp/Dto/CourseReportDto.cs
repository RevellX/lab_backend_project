namespace AppCore.Dto;

public sealed record CourseReportDto
{
    public Guid CourseId { get; init; }
    public string CourseCode { get; init; } = string.Empty;
    public string CourseName { get; init; } = string.Empty;
    public int TotalEnrolledStudents { get; init; }
    public int StudentsWithFinalGrade { get; init; }
    public int PassedStudents { get; init; }
    public int FailedStudents { get; init; }
    public double PassRate { get; init; }
    public double AverageFinalGrade { get; init; }
}

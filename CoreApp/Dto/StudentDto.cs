using System.Runtime.InteropServices.JavaScript;
using CoreApp.Dto;
using CoreApp.Entities;

namespace AppCore.Dto;

public sealed record StudentSummaryDto : PersonDto
{
    public Guid Id { get; init; }
    public string AlbumId { get; init; } = string.Empty;
    public string ProgramName { get; init; } = string.Empty;
    public int YearOfStudy { get; init; }
    public string Status { get; init; } = string.Empty;
    
    public static StudentSummaryDto FromEntity(Student student)
    {
        return new StudentSummaryDto
        {   
            Id =  student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Email = student.Email,
            AlbumId = student.AlbumId,
            ProgramName = student.DegreeProgram?.Name ?? string.Empty,
            YearOfStudy =  student.YearOfStudy,
            Status = student.Status.ToDisplayString(),
        };
    }
}

public sealed record StudentDetailDto : PersonDto
{
    public Guid Id  { get; init; }
    public string AlbumId { get; init; } = string.Empty;
    public string ProgramCode { get; init; } = string.Empty;
    public string ProgramName { get; init; } = string.Empty;
    public int? EnrollmentYear { get; init; }
    public int YearOfStudy { get; init; }
    public string Status { get; init; } = string.Empty;
    public double GradePointAverage { get; init; }
    public int TotalEctsEarned { get; init; }
    public bool IsEligibleForDiploma { get; init; }
    
    public static StudentDetailDto FromEntity(Student student)
    {
        return new StudentDetailDto
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Email = student.Email,
            AlbumId = student.AlbumId,
            ProgramName = student.DegreeProgram?.Name ?? string.Empty,
            YearOfStudy =  student.YearOfStudy,
            Status = student.Status.ToDisplayString(),
            ProgramCode = student.DegreeProgram?.Code ?? string.Empty,
            EnrollmentYear = student.EnrollmentYear?.YearFrom,
            GradePointAverage = 0.0,
            TotalEctsEarned = 0,
            IsEligibleForDiploma = false
        };
    }
}

public sealed record StudentCreateDto : PersonCreateDto
{
    public string AlbumId { get; init; } = string.Empty;
    public int YearOfStudy { get; init; } = 1;
    public string ProgramCode { get; init; } = string.Empty;
    public int EnrollmentYearFrom { get; init; }

    public static Student ToEntity(StudentCreateDto student)
    {
        return new Student
        {
            FirstName = student.FirstName,
            LastName = student.LastName,
            NationalId = student.NationalId,
            Email = student.Email,
            AlbumId = student.AlbumId, // Should it be auto-generated?
            YearOfStudy = student.YearOfStudy,
            EnrollmentYear = new AcademicYear() { YearFrom = student.EnrollmentYearFrom }
        };
    }
}

public sealed record StudentUpdateDto : PersonDto
{
    public Guid Id { get; init; }
    public int YearOfStudy { get; init; }
    public StudentStatus Status { get; init; }
    public string ProgramCode { get; init; } = string.Empty;
    
    public static Student ToEntity(StudentUpdateDto student)
    {
        return new Student
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Email = student.Email,
            YearOfStudy = student.YearOfStudy,
            Status = student.Status,
            // DegreeProgram = student.ProgramCode, // Get DegreeProgram form
        };
    }
}

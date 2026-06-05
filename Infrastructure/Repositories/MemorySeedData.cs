using CoreApp.Entities;

namespace Infrastructure.Repositories;

internal static class MemorySeedData
{
    public static readonly DegreeProgram ComputerScience = new()
    {
        Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce981"),
        Code = "CS",
        Name = "Computer Science",
        Faculty = "Faculty of Computer Science",
        DegreeType = DegreeType.Engineering,
        DurationYears = 4,
        MinEctsForDiploma = 240
    };
    
    public static readonly DegreeProgram Management = new()
    {
        Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce982"),
        Code = "MG",
        Name = "Management",
        Faculty = "Faculty of Management",
        DegreeType = DegreeType.Engineering,
        DurationYears = 4,
        MinEctsForDiploma = 240
    };

    public static readonly AcademicYear Summer2025 = new()
    {
        Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce983"),
        YearFrom = 2025,
        YearTo = 2025,
        Name = "Summer 2025"
    };
    
    public static readonly AcademicYear Winter2025 = new()
    {
        Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce984"),
        YearFrom = 2025,
        YearTo = 2026,
        Name = "Winter 2025"
    };
    
    public static readonly AcademicYear Summer2026 = new()
    {
        Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce985"),
        YearFrom = 2026,
        YearTo = 2026,
        Name = "Summer 2026"
    };
    
    public static readonly AcademicYear Winter2026 = new()
    {
        Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce986"),
        YearFrom = 2026,
        YearTo = 2027,
        Name = "Winter 2026"
    };

    public static readonly Course DotNetProgramming = new()
    {
        Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce987"),
        Code = ".NET",
        Name = "DotNet Programming",
        EctsCredits = "4",
        CompletionType = CompletionType.CreditWithGrade,
        Semester = Semester.Summer,
        AcademicYear = Summer2025,
        DegreeProgram = ComputerScience
    };

    public static readonly Course SQLDatabases = new()
    {
        Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce988"),
        Code = "SQL",
        Name = "SQL Databases",
        EctsCredits = "6",
        CompletionType = CompletionType.Exam,
        Semester = Semester.Summer,
        AcademicYear = Winter2025,
        DegreeProgram = ComputerScience
    };

    public static readonly Course Speech = new()
    {
        Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce989"),
        Code = "Speech",
        Name = "Speech",
        EctsCredits = "0",
        CompletionType = CompletionType.CreditWithoutGrade,
        Semester = Semester.Summer,
        AcademicYear = Winter2025,
        DegreeProgram = Management
    };
    
    public static readonly Student Maciek = new()
    {
        Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce990"),
        NationalId = "01456637591",
        AlbumId = "15778",
        DegreeProgram = Management,
        Email = "maciek@wsei.edu.pl",
        EnrollmentYear = Summer2025,
        FirstName = "Maciek",
        LastName = "Maćkowski"
    };
    
    public static readonly Student Agata = new()
    {
        Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce991"),
        NationalId = "01456637591",
        AlbumId = "15779",
        DegreeProgram = ComputerScience,
        Email = "agata@wsei.edu.pl",
        EnrollmentYear = Summer2025,
        FirstName = "Agata",
        LastName = "Agatowska"
    };
}

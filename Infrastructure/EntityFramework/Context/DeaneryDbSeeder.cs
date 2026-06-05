using CoreApp.Entities;
using Infrastructure.Repositories;
using Infrastructure.EntityFramework.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Context;

public static class DeaneryDbSeeder
{
    private static readonly (string RoleName, string Description)[] Roles =
    [
        ("Admin", "Full access to the application"),
        ("User", "Standard application access")
    ];

    private static readonly DefaultUser[] DefaultUsers =
    [
        new DefaultUser(
            "adam@wsei.edu.pl",
            "Admin",
            string.Empty,
            "Administration",
            "Admin",
            "12345678?abC"),
        new DefaultUser(
            "bogdan@wsei.edu.pl",
            "Bogdan",
            string.Empty,
            "General",
            "User",
            "12345678?abC")
    ];

    public static async Task SeedAsync(
        DeaneryDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager)
    {
        await context.Database.MigrateAsync();

        await SeedIdentityAsync(userManager, roleManager);
        await SeedDomainAsync(context);
    }

    private static async Task SeedDomainAsync(DeaneryDbContext context)
    {
        if (await context.DegreePrograms.AnyAsync())
        {
            return;
        }
        
        var computerScience = CloneDegreeProgram(MemorySeedData.ComputerScience);
        var management = CloneDegreeProgram(MemorySeedData.Management);

        var summer2025 = CloneAcademicYear(MemorySeedData.Summer2025, isActive: false);
        var winter2025 = CloneAcademicYear(MemorySeedData.Winter2025, isActive: false);
        var summer2026 = CloneAcademicYear(MemorySeedData.Summer2026, isActive: true);
        var winter2026 = CloneAcademicYear(MemorySeedData.Winter2026, isActive: false);

        context.DegreePrograms.AddRange(computerScience, management);
        context.AcademicYears.AddRange(summer2025, winter2025, summer2026, winter2026);

        context.Courses.AddRange(
            CloneCourse(MemorySeedData.DotNetProgramming, summer2025.Id, computerScience.Id),
            CloneCourse(MemorySeedData.SQLDatabases, winter2025.Id, computerScience.Id),
            CloneCourse(MemorySeedData.Speech, winter2025.Id, management.Id));

        context.Lecturers.AddRange(
            new Lecturer
            {
                Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce992"),
                FirstName = "Marek",
                LastName = "Rosa",
                Email = "marek.rosa@gmail.com",
                NationalId = "PL",
                Title = "Doctor",
                Faculty = "Math"
            },
            new Lecturer
            {
                Id = Guid.Parse("adfa0150-f103-4539-97c1-9ab7892ce993"),
                FirstName = "Weronika",
                LastName = "Wrona",
                Email = "we-wrona@gmail.com",
                NationalId = "PL",
                Title = "Engineer",
                Faculty = "Mechanics"
            });

        context.Students.AddRange(
            CloneStudent(MemorySeedData.Maciek, management.Id, summer2025.Id, 2),
            CloneStudent(MemorySeedData.Agata, computerScience.Id, summer2025.Id, 3));

        await context.SaveChangesAsync();
    }

    private static async Task SeedIdentityAsync(
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager)
    {
        foreach (var (roleName, description) in Roles)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var role = new AppRole(roleName, description);
            var result = await roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create role '{roleName}': {string.Join(", ", result.Errors.Select(error => error.Description))}");
            }
        }

        foreach (var defaultUser in DefaultUsers)
        {
            var user = await userManager.FindByEmailAsync(defaultUser.Email);
            if (user is null)
            {
                user = new AppUser
                {
                    UserName = defaultUser.Email,
                    Email = defaultUser.Email,
                    FirstName = defaultUser.FirstName,
                    LastName = defaultUser.LastName,
                    FullName = string.Join(" ", new[] { defaultUser.FirstName, defaultUser.LastName }.Where(value => !string.IsNullOrWhiteSpace(value))),
                    Department = defaultUser.Department,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(user, defaultUser.Password);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create user '{defaultUser.Email}': {string.Join(", ", createResult.Errors.Select(error => error.Description))}");
                }
            }

            if (!await userManager.IsInRoleAsync(user, defaultUser.RoleName))
            {
                var roleResult = await userManager.AddToRoleAsync(user, defaultUser.RoleName);
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to add user '{defaultUser.Email}' to role '{defaultUser.RoleName}': {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
                }
            }
        }
    }

    private static DegreeProgram CloneDegreeProgram(DegreeProgram source)
    {
        return new DegreeProgram
        {
            Id = source.Id,
            Code = source.Code,
            Name = source.Name,
            Faculty = source.Faculty,
            DegreeType = source.DegreeType,
            DurationYears = source.DurationYears,
            MinEctsForDiploma = source.MinEctsForDiploma
        };
    }

    private static AcademicYear CloneAcademicYear(AcademicYear source, bool isActive)
    {
        return new AcademicYear
        {
            Id = source.Id,
            YearFrom = source.YearFrom,
            YearTo = source.YearTo,
            isActive = isActive,
            Name = source.Name
        };
    }

    private static Course CloneCourse(Course source, Guid academicYearId, Guid degreeProgramId)
    {
        return new Course
        {
            Id = source.Id,
            Code = source.Code,
            Name = source.Name,
            EctsCredits = source.EctsCredits,
            CompletionType = source.CompletionType,
            Semester = source.Semester,
            AcademicYearId = academicYearId,
            DegreeProgramId = degreeProgramId
        };
    }

    private static Student CloneStudent(Student source, Guid degreeProgramId, Guid enrollmentYearId, int yearOfStudy)
    {
        return new Student
        {
            Id = source.Id,
            FirstName = source.FirstName,
            LastName = source.LastName,
            Email = source.Email,
            NationalId = source.NationalId,
            AlbumId = source.AlbumId,
            YearOfStudy = yearOfStudy,
            DegreeProgramId = degreeProgramId,
            EnrollmentYearId = enrollmentYearId,
            ProgramName = source.DegreeProgram?.Name ?? string.Empty,
            Status = StudentStatus.Active
        };
    }

    private sealed record DefaultUser(
        string Email,
        string FirstName,
        string LastName,
        string Department,
        string RoleName,
        string Password);
}

using Infrastructure.EntityFramework.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CoreApp.Entities;

namespace Infrastructure.EntityFramework.Context;

public class DeaneryDbContext: IdentityDbContext<AppUser, AppRole, string>
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Lecturer> Lecturers => Set<Lecturer>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<DegreeProgram> DegreePrograms => Set<DegreeProgram>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    
    public DeaneryDbContext()
    {
    }

    public DeaneryDbContext(DbContextOptions<DeaneryDbContext> options) :
        base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.Entity<AppUser>(entity =>
        {
            entity.Property(u => u.FirstName).HasMaxLength(100);
            entity.Property(u => u.LastName).HasMaxLength(100);
            entity.Property(u => u.Department).HasMaxLength(100);
        });
        
        builder.Entity<AppRole>(entity =>
        {
            entity.Property(r => r.Name).HasMaxLength(20);
            entity.Property(r => r.Description).HasMaxLength(1024);
        });

        builder.Entity<Student>(entity =>
        {
            entity.HasOne(student => student.DegreeProgram)
                .WithMany()
                .HasForeignKey(student => student.DegreeProgramId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(student => student.EnrollmentYear)
                .WithMany()
                .HasForeignKey(student => student.EnrollmentYearId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Course>(entity =>
        {
            entity.HasOne(course => course.AcademicYear)
                .WithMany()
                .HasForeignKey(course => course.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(course => course.DegreeProgram)
                .WithMany()
                .HasForeignKey(course => course.DegreeProgramId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(course => course.Enrollments)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "CourseEnrollments",
                    right => right
                        .HasOne<Student>()
                        .WithMany()
                        .HasForeignKey("StudentId")
                        .OnDelete(DeleteBehavior.Cascade),
                    left => left
                        .HasOne<Course>()
                        .WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.Cascade));
        });

        builder.Entity<Lecturer>(entity =>
        {
            entity.HasMany(lecturer => lecturer.TaughtCourses)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "LecturerCourses",
                    right => right
                        .HasOne<Course>()
                        .WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.Cascade),
                    left => left
                        .HasOne<Lecturer>()
                        .WithMany()
                        .HasForeignKey("LecturerId")
                        .OnDelete(DeleteBehavior.Cascade));
        });

        builder.Entity<Grade>(entity =>
        {
            entity.HasOne(grade => grade.Student)
                .WithMany()
                .HasForeignKey(grade => grade.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(grade => grade.Course)
                .WithMany()
                .HasForeignKey(grade => grade.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(grade => grade.Lecturer)
                .WithMany()
                .HasForeignKey(grade => grade.LecturerId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(grade => grade.AcademicYear)
                .WithMany()
                .HasForeignKey(grade => grade.AcademicYearId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<AcademicYear>(entity =>
        {
            entity.Property(year => year.Name).HasMaxLength(100);
        });
    }
}

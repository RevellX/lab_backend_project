using CoreApp.Exceptions;

namespace Infrastructure.EntityFramework.Services;

using AppCore.Dto;
using CoreApp.Entities;
using CoreApp.Repositories;
using CoreApp.Services;

public class EfStudentService(IUniversityUnitOfWork unitOfWork) : IStudentService
{
    public async Task<PagedResult<StudentSummaryDto>> FindAllStudentsPaged(int page, int size)
    {
        var people = await unitOfWork.Students.FindPagedAsync(page, size);
        var items=  people.Items.Select(StudentSummaryDto.FromEntity
        ).ToList();
        return new PagedResult<StudentSummaryDto>(items, people.TotalCount, people.Page, people.PageSize);
    }

    public async Task<Student> FindByIdAsync(Guid id)
    {
        var student = await unitOfWork.Students.FindByIdAsync(id);
        if (student is null)
        {
            throw new StudentNotFoundException($"Student with ID {id} was not found.");
        }
        return student;
    }

    public async Task<StudentDetailDto> AddStudentAsync(StudentCreateDto student)
    {
        var entity = StudentCreateDto.ToEntity(student);
        var degreeProgram = await FindDegreeProgramByCode(student.ProgramCode);
        var enrollmentYear = await FindEnrollmentYearByStartYear(student.EnrollmentYearFrom);
        entity.DegreeProgram = degreeProgram;
        entity.DegreeProgramId = degreeProgram.Id;
        entity.ProgramName = degreeProgram.Name;
        entity.EnrollmentYear = enrollmentYear;
        entity.EnrollmentYearId = enrollmentYear.Id;

        entity = await unitOfWork.Students.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return StudentDetailDto.FromEntity(entity);
    }

    public async Task<StudentDetailDto> UpdateStudentAsync(StudentUpdateDto student)
    {
        var entity = await unitOfWork.Students.FindByIdAsync(student.Id);
        if (entity is null)
        {
            throw new StudentNotFoundException($"Student with ID {student.Id} was not found.");
        }

        entity.FirstName = student.FirstName;
        entity.LastName = student.LastName;
        entity.Email = student.Email;
        entity.YearOfStudy = student.YearOfStudy;
        entity.Status = student.Status;

        if (!string.IsNullOrWhiteSpace(student.ProgramCode))
        {
            var degreeProgram = await FindDegreeProgramByCode(student.ProgramCode);
            entity.DegreeProgram = degreeProgram;
            entity.DegreeProgramId = degreeProgram.Id;
            entity.ProgramName = degreeProgram.Name;
        }

        entity = await unitOfWork.Students.UpdateAsync(entity);
        await unitOfWork.SaveChangesAsync();

        return StudentDetailDto.FromEntity(entity);
    }

    public async Task<GradeDto> AddGrade(Guid studentId, GradeCreateDto gradeCreateDto)
    {
        var student = await unitOfWork.Students.FindByIdAsync(studentId);
        if (student is null) throw new StudentNotFoundException($"Student with ID {studentId} was not found.");
        var course = await unitOfWork.Courses.FindByIdAsync(gradeCreateDto.CourseId);
        if (course is null) throw new CourseNotFoundException($"Course with ID {gradeCreateDto.CourseId} was not found.");
        Lecturer? lecturer = null;
        if (gradeCreateDto.LecturerId.HasValue)
        {
            lecturer = await unitOfWork.Lecturers.FindByIdAsync(gradeCreateDto.LecturerId.Value);
            if (lecturer is null) throw new LecturerNotFoundException($"Lecturer with ID {gradeCreateDto.LecturerId} was not found.");
        }
            
        AcademicYear? academicYear = null;
        if (gradeCreateDto.AcademicYearId.HasValue)
        {
            academicYear = await unitOfWork.AcademicYears.FindByIdAsync(gradeCreateDto.AcademicYearId.Value);   
            if (academicYear is null) throw new AcademicYearNotFoundException($"Academic Year with ID {gradeCreateDto.AcademicYearId} was not found.");
        }
        var grade = GradeCreateDto.ToEntity(gradeCreateDto);
        grade.Student = student;
        grade.Course = course;
        grade.Lecturer = lecturer;
        grade.AcademicYear = academicYear;
        grade = await unitOfWork.Grades.AddAsync(grade);
        await unitOfWork.SaveChangesAsync();
        return GradeDto.FromEntity(grade);
    }

    public async Task<StudentDetailDto> UpdateStatusAsync(Guid studentId, StudentStatus status)
    {
        var entity = await unitOfWork.Students.FindByIdAsync(studentId);
        if (entity is null)
        {
            throw new StudentNotFoundException($"Student with ID {studentId} was not found.");
        }

        entity.Status = status;
        entity = await unitOfWork.Students.UpdateAsync(entity);
        await unitOfWork.SaveChangesAsync();

        return StudentDetailDto.FromEntity(entity);
    }

    private async Task<DegreeProgram> FindDegreeProgramByCode(string programCode)
    {
        var degreePrograms = await unitOfWork.DegreePrograms.FindAllAsync();
        var degreeProgram = degreePrograms.FirstOrDefault(program =>
            string.Equals(program.Code, programCode, StringComparison.OrdinalIgnoreCase));

        if (degreeProgram is null)
        {
            throw new DegreeProgramNotFoundException($"Degree program with code {programCode} was not found.");
        }

        return degreeProgram;
    }

    private async Task<AcademicYear> FindEnrollmentYearByStartYear(int yearFrom)
    {
        var academicYears = await unitOfWork.AcademicYears.FindAllAsync();
        var academicYear = academicYears
            .Where(year => year.YearFrom == yearFrom)
            .OrderBy(year => year.YearTo - year.YearFrom)
            .ThenBy(year => year.Name)
            .FirstOrDefault();

        if (academicYear is null)
        {
            throw new AcademicYearNotFoundException($"Academic year starting in {yearFrom} was not found.");
        }

        return academicYear;
    }
    // pozostałe metody
}

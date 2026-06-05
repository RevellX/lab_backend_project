using AppCore.Dto;
using CoreApp.Entities;
using CoreApp.Exceptions;
using CoreApp.Repositories;
using CoreApp.Services;

namespace Infrastructure.Services;

public class MemoryCourseService(IUniversityUnitOfWork unitOfWork) : ICourseService
{
    public async Task<PagedResult<CourseDto>> FindAllCoursesPaged(int page, int size)
    {
        var courses = await unitOfWork.Courses.FindPagedAsync(page, size);
        var items = courses.Items.Select(CourseDto.FromEntity).ToList();
        return new PagedResult<CourseDto>(items, courses.TotalCount, courses.Page, courses.PageSize);
    }

    public async Task<CourseDto> FindByIdAsync(Guid id)
    {
        var course = await unitOfWork.Courses.FindByIdAsync(id);
        if (course is null)
        {
            throw new CourseNotFoundException($"Course with ID {id} was not found.");
        }

        return CourseDto.FromEntity(course);
    }

    public async Task<CourseReportDto> GetCourseReportAsync(Guid courseId)
    {
        var course = await unitOfWork.Courses.FindByIdAsync(courseId);
        if (course is null)
        {
            throw new CourseNotFoundException($"Course with ID {courseId} was not found.");
        }

        var grades = await unitOfWork.Grades.FindAllForCourseAsync(courseId);
        var finalGrades = grades
            .Where(grade => grade.GradeType == GradeType.Final)
            .GroupBy(grade => grade.StudentId)
            .Select(group => group
                .OrderByDescending(grade => grade.Date)
                .ThenByDescending(grade => grade.Id)
                .First())
            .ToList();

        var passedStudents = finalGrades.Count(grade => grade.GradeValue.Value() > 2.0);
        var failedStudents = finalGrades.Count - passedStudents;
        var passRate = finalGrades.Count == 0 ? 0.0 : (double)passedStudents / finalGrades.Count * 100.0;
        var averageFinalGrade = finalGrades.Count == 0
            ? 0.0
            : finalGrades.Average(grade => grade.GradeValue.Value());

        return new CourseReportDto
        {
            CourseId = course.Id,
            CourseCode = course.Code,
            CourseName = course.Name,
            TotalEnrolledStudents = course.Enrollments.Count,
            StudentsWithFinalGrade = finalGrades.Count,
            PassedStudents = passedStudents,
            FailedStudents = failedStudents,
            PassRate = passRate,
            AverageFinalGrade = averageFinalGrade
        };
    }

    public async Task<CourseDto> AddCourseAsync(CourseCreateDto course)
    {
        var entity = CourseCreateDto.ToEntity(course);
        await SetReferences(entity, course.AcademicYearId, course.DegreeProgramId);

        entity = await unitOfWork.Courses.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return CourseDto.FromEntity(entity);
    }

    public async Task<CourseDto> UpdateCourseAsync(CourseUpdateDto course)
    {
        var entity = await unitOfWork.Courses.FindByIdAsync(course.Id);
        if (entity is null)
        {
            throw new CourseNotFoundException($"Course with ID {course.Id} was not found.");
        }

        entity.Code = course.Code;
        entity.Name = course.Name;
        entity.EctsCredits = course.EctsCredits;
        entity.CompletionType = Enum.Parse<CompletionType>(course.CompletionType, ignoreCase: true);
        entity.Semester = Enum.Parse<Semester>(course.Semester, ignoreCase: true);
        await SetReferences(entity, course.AcademicYearId, course.DegreeProgramId);

        entity = await unitOfWork.Courses.UpdateAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return CourseDto.FromEntity(entity);
    }

    public async Task<CourseDto> AssignStudentAsync(Guid courseId, Guid studentId)
    {
        var course = await FindCourseEntity(courseId);
        var student = await unitOfWork.Students.FindByIdAsync(studentId);
        if (student is null)
        {
            throw new CourseNotFoundException($"Student with ID {studentId} was not found.");
        }

        course.EnrollStudent(student);
        course = await unitOfWork.Courses.UpdateAsync(course);
        await unitOfWork.SaveChangesAsync();
        return CourseDto.FromEntity(course);
    }

    public async Task<CourseDto> RemoveStudentAsync(Guid courseId, Guid studentId)
    {
        var course = await FindCourseEntity(courseId);
        if (!course.RemoveStudent(studentId))
        {
            throw new CourseNotFoundException($"Student with ID {studentId} was not assigned to course with ID {courseId}.");
        }

        course = await unitOfWork.Courses.UpdateAsync(course);
        await unitOfWork.SaveChangesAsync();
        return CourseDto.FromEntity(course);
    }

    private async Task SetReferences(Course course, Guid? academicYearId, Guid? degreeProgramId)
    {
        course.AcademicYear = null;
        course.DegreeProgram = null;

        if (academicYearId.HasValue)
        {
            course.AcademicYear = await unitOfWork.AcademicYears.FindByIdAsync(academicYearId.Value);
            if (course.AcademicYear is null)
            {
                throw new CourseNotFoundException($"Academic year with ID {academicYearId} was not found.");
            }
        }

        if (degreeProgramId.HasValue)
        {
            course.DegreeProgram = await unitOfWork.DegreePrograms.FindByIdAsync(degreeProgramId.Value);
            if (course.DegreeProgram is null)
            {
                throw new CourseNotFoundException($"Degree program with ID {degreeProgramId} was not found.");
            }
        }
    }

    private async Task<Course> FindCourseEntity(Guid courseId)
    {
        var course = await unitOfWork.Courses.FindByIdAsync(courseId);
        if (course is null)
        {
            throw new CourseNotFoundException($"Course with ID {courseId} was not found.");
        }

        return course;
    }
}

using CoreApp.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.Infrastructure;

public class ProblemDetailsExceptionHandler(
    ProblemDetailsFactory factory, ILogger<ProblemDetailsExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is LecturerNotFoundException)
        {
            return await WriteProblemDetailsAsync(
                context,
                exception,
                StatusCodes.Status404NotFound,
                "Lecturer not found",
                "Resource not found",
                cancellationToken);
        }

        if (exception is StudentNotFoundException)
        {
            return await WriteProblemDetailsAsync(
                context,
                exception,
                StatusCodes.Status404NotFound,
                "Student not found",
                "Resource not found",
                cancellationToken);
        }

        if (exception is CourseNotFoundException)
        {
            return await WriteProblemDetailsAsync(
                context,
                exception,
                StatusCodes.Status404NotFound,
                "Course not found",
                "Resource not found",
                cancellationToken);
        }

        if (exception is AcademicYearNotFoundException)
        {
            return await WriteProblemDetailsAsync(
                context,
                exception,
                StatusCodes.Status404NotFound,
                "Academic year not found",
                "Resource not found",
                cancellationToken);
        }

        if (exception is DegreeProgramNotFoundException)
        {
            return await WriteProblemDetailsAsync(
                context,
                exception,
                StatusCodes.Status404NotFound,
                "Degree program not found",
                "Resource not found",
                cancellationToken);
        }

        if (exception is GradeNotFoundException)
        {
            return await WriteProblemDetailsAsync(
                context,
                exception,
                StatusCodes.Status404NotFound,
                "Grade not found",
                "Resource not found",
                cancellationToken);
        }

        if (exception is EntityNotFoundException)
        {
            return await WriteProblemDetailsAsync(
                context,
                exception,
                StatusCodes.Status404NotFound,
                "Entity not found",
                "Resource not found",
                cancellationToken);
        }

        return false;
    }

    private async ValueTask<bool> WriteProblemDetailsAsync(
        HttpContext context,
        Exception exception,
        int statusCode,
        string title,
        string type,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Exception '{Message}' handled!", exception.Message);
        var problem = factory.CreateProblemDetails(
            context,
            statusCode,
            title,
            type,
            detail: exception.Message
        );
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}

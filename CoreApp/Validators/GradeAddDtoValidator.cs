using AppCore.Dto;
using CoreApp.Entities;
using FluentValidation;

namespace CoreApp.Validators;

public class GradeAddDtoValidator : AbstractValidator<GradeCreateDto>
{
    public GradeAddDtoValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty()
            .WithMessage("Musisz podać poprawne ID studenta.");

        RuleFor(x => x.CourseId)
            .NotEmpty()
            .WithMessage("Musisz podać poprawne ID kursu.");

        RuleFor(x => x.GradeType)
            .IsEnumName(typeof(GradeType), caseSensitive: false)
            .WithMessage("Podany typ oceny jest nieprawidłowy.");
    }
}

public class GradeUpdateDtoValidator : AbstractValidator<GradeUpdateDto>
{
    public GradeUpdateDtoValidator()
    {
        RuleFor(x => x.GradeType)
            .IsEnumName(typeof(GradeType), caseSensitive: false)
            .WithMessage("Podany typ oceny jest nieprawidłowy.");
    }
}

public class GradeCreateForStudentDtoValidator : AbstractValidator<GradeCreateForStudentDto>
{
    public GradeCreateForStudentDtoValidator()
    {
        RuleFor(x => x.CourseId)
            .NotEmpty()
            .WithMessage("Musisz podać poprawne ID kursu.");

        RuleFor(x => x.GradeType)
            .IsEnumName(typeof(GradeType), caseSensitive: false)
            .WithMessage("Podany typ oceny jest nieprawidłowy.");
    }
}

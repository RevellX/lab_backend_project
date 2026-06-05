using AppCore.Dto;
using CoreApp.Entities;
using FluentValidation;

namespace CoreApp.Validators;

public class CourseCreateDtoValidator : AbstractValidator<CourseCreateDto>
{
    public CourseCreateDtoValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Kod kursu jest wymagany.")
            .MaximumLength(50).WithMessage("Kod kursu nie może przekraczać 50 znaków.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nazwa kursu jest wymagana.")
            .MaximumLength(200).WithMessage("Nazwa kursu nie może przekraczać 200 znaków.");

        RuleFor(x => x.EctsCredits)
            .NotEmpty().WithMessage("Liczba punktów ECTS jest wymagana.");

        RuleFor(x => x.CompletionType)
            .NotEmpty().WithMessage("Typ zaliczenia jest wymagany.")
            .IsEnumName(typeof(CompletionType), caseSensitive: false)
            .WithMessage("Podany typ zaliczenia jest nieprawidłowy.");

        RuleFor(x => x.Semester)
            .NotEmpty().WithMessage("Semestr jest wymagany.")
            .IsEnumName(typeof(Semester), caseSensitive: false)
            .WithMessage("Podany semestr jest nieprawidłowy.");
    }
}

public class CourseUpdateDtoValidator : AbstractValidator<CourseUpdateDto>
{
    public CourseUpdateDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Musisz podać poprawne ID kursu.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Kod kursu jest wymagany.")
            .MaximumLength(50).WithMessage("Kod kursu nie może przekraczać 50 znaków.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nazwa kursu jest wymagana.")
            .MaximumLength(200).WithMessage("Nazwa kursu nie może przekraczać 200 znaków.");

        RuleFor(x => x.EctsCredits)
            .NotEmpty().WithMessage("Liczba punktów ECTS jest wymagana.");

        RuleFor(x => x.CompletionType)
            .NotEmpty().WithMessage("Typ zaliczenia jest wymagany.")
            .IsEnumName(typeof(CompletionType), caseSensitive: false)
            .WithMessage("Podany typ zaliczenia jest nieprawidłowy.");

        RuleFor(x => x.Semester)
            .NotEmpty().WithMessage("Semestr jest wymagany.")
            .IsEnumName(typeof(Semester), caseSensitive: false)
            .WithMessage("Podany semestr jest nieprawidłowy.");

    }
}

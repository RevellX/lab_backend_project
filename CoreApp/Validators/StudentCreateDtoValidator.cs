using AppCore.Dto;
using FluentValidation;

namespace CoreApp.Validators;

public class StudentCreateDtoValidator : AbstractValidator<StudentCreateDto>
{
    public StudentCreateDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Imię jest wymagane.")
            .MaximumLength(100).WithMessage("Imię nie może przekraczać 100 znaków.")
            .Matches(@"^[\p{L}\s\-]+$").WithMessage("Imię zawiera niedozwolone znaki.");
        
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Nazwisko jest wymagane.")
            .MaximumLength(200).WithMessage("Nazwisko nie może przekraczać 200 znaków.")
            .Matches(@"^[\p{L}\s\-]+$").WithMessage("Nazwisko zawiera niedozwolone znaki.");
        
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email jest wymagany.")
            .EmailAddress().WithMessage("Nieprawidłowy format adresu email.")
            .MaximumLength(200);
        
        RuleFor(x => x.YearOfStudy)
            .Must(year => year >= 1 && year <= 5)
            .WithMessage("Niepoprawny rok studiów.");

        RuleFor(x => x.ProgramCode)
            .NotEmpty().WithMessage("Kod kierunku studiów jest wymagany.")
            .MaximumLength(50).WithMessage("Kod kierunku studiów nie może przekraczać 50 znaków.");

        RuleFor(x => x.NationalId)
            .MaximumLength(20).WithMessage("Numer dowodu nie może przekraczać 20 znaków");

        RuleFor(x => x.EnrollmentYearFrom)
            .Must(year => year >= 2000 && year <= 2027).WithMessage("Rok rozpoczęcia nie może być mniejszy od 2000 oraz większy od 2027");
    }
}

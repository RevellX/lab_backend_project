using CoreApp.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoreApp.Module;

public static class ContactsModule
{
    public static IServiceCollection AddContactsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Rejestracja walidatorów
        services.AddValidatorsFromAssemblyContaining<CreatePersonDtoValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdatePersonDtoValidator>();
        services.AddValidatorsFromAssemblyContaining<GradeAddDtoValidator>();
        services.AddFluentValidationAutoValidation();
        return services;
    }
}

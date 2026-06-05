using CoreApp.Module;
using Infrastructure.EntityFramework.Context;
using Infrastructure.EntityFramework.Entities;
using Infrastructure.EntityFramework.Repositories;
using Infrastructure.EntityFramework.Services;
using Infrastructure.EntityFramework.UnitOfWork;
using CoreApp.Repositories;
using CoreApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
        
builder.Services.AddControllers();
        
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();

builder.Services.AddContactsModule(builder.Configuration);

builder.Services.AddDbContext<DeaneryDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AppUser, AppRole>()
    .AddEntityFrameworkStores<DeaneryDbContext>();

builder.Services.AddScoped<IStudentRepository, EfStudentRepository>();
builder.Services.AddScoped<ILecturerRepository, EfLecturerRepository>();
builder.Services.AddScoped<IGradeRepository, EfGradeRepository>();
builder.Services.AddScoped<ICourseRepository, EfCourseRepository>();
builder.Services.AddScoped<IDegreeProgramRepository, EfDegreeProgramRepository>();
builder.Services.AddScoped<IAcademicYearRepository, EfAcademicYearRepository>();

builder.Services.AddScoped<IUniversityUnitOfWork, EfUniversityUnitOfWork>();
builder.Services.AddScoped<IStudentService, EfStudentService>();
builder.Services.AddScoped<ILecturerService, EfLecturerService>();
builder.Services.AddScoped<IGradeService, EfGradeService>();
builder.Services.AddScoped<ICourseService, EfCourseService>();
builder.Services.AddScoped<IDegreeProgramService, EfDegreeProgramService>();
builder.Services.AddScoped<IAcademicYearService, EfAcademicYearService>();

// Exceptions handling
builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();    
builder.Services.AddProblemDetails();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DeaneryDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
    await DeaneryDbSeeder.SeedAsync(context, userManager, roleManager);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();          
app.Run();

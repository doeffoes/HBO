using DataAccess.DbConnection;
using DotNetEnv;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Service.MedicalProfessional;
using Service.MedicalRecord;
using Service.Interfaces;
using Service.Account;
using Microsoft.AspNetCore.Authentication.Cookies;
using API.Utils.Enums;
using DataAccess.Repositories.Interfaces;
using DataAccess.Repositories.MedicalProfessional;
using DataAccess.Repositories.MedicalRecordRepo;
using DataAccess.EntityMappers;
using DataAccess.Repositories.UserRepository;
using DataAccess.Repositories.SessionRepository;
using DataAccess.Repositories.PasswordRepository;
using Service;

var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddEventSourceLogger();

// Load environment variables
Env.Load();
if (builder.Environment.EnvironmentName == "Testing")
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseInMemoryDatabase("InMemoryDbForTesting"));
}
else
{
    var connectionString = Env.GetString("DATABASE_URL");
    if (string.IsNullOrEmpty(connectionString))
    {
        throw new InvalidOperationException("The connection string was not found in the environment variables.");
    }

    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connectionString));
}
// Add services to the container

var config = new TypeAdapterConfig();
config.Scan(typeof(MyMapsterRegister).Assembly);

builder.Services.AddSingleton(config);
builder.Services.AddSingleton<IMapper, ServiceMapper>();
builder.Services.AddScoped<IMedicalProfessionalService, MedicalProfessionalService>();
builder.Services.AddScoped<IMedicalRecordService, MedicalRecordService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<IMedicalProfessionalRepository, MedicalProfessionalRepository>();
builder.Services.AddScoped<IMedicalRecordRepository, MedicalRecordRepository>();
builder.Services.AddScoped<IPasswordRepository, PasswordRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularLocalhost",
        builder =>
        {
            builder.WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/api/account/login";
        options.AccessDeniedPath = "/api/account/accessdenied";
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequirePatientRole", policy =>
        policy.RequireClaim("UserType", UserType.Patient.ToString()));
    options.AddPolicy("RequireMedicalProfessionalRole", policy =>
        policy.RequireClaim("UserType", UserType.MedicalProfessional.ToString()));
    options.AddPolicy("RequireDentistRole", policy =>
        policy.RequireClaim("UserType", UserType.Dentist.ToString()));
    options.AddPolicy("RequireAdminRole", policy =>
        policy.RequireClaim("UserType", UserType.Admin.ToString()));
});

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    DbInitializer.Initialize(context);

}

app.UseCors("AllowAngularLocalhost");

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
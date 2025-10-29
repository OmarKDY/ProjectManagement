using Autofac;
using Autofac.Extensions.DependencyInjection;
using FluentValidation.AspNetCore;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using ProjectManagement.Infrastructure.Data;
using ProjectManagement.Infrastructure.Hubs;
using ProjectManagement.Infrastructure.Jobs;
using ProjectManagement.Infrastructure.Services;
using ProjectManagement.Core.Interfaces;
using ProjectManagement.API.Services;
using ProjectManagement.Application.Features.Projects.Commands.CreateProject;
using Hangfire.Dashboard;
using ProjectManagement.Core.Entities;
using ProjectManagement.Core.Enums;
using ProjectManagement.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<CreateProjectCommandValidator>());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Project Management API",
        Version = "v1",
        Description = "A comprehensive Project Management API with real-time features, bulk operations, and advanced security"
    });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Database Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("ProjectManagement.Infrastructure")));

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]))
        };

        // SignalR JWT support
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/taskHub"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("ProjectManagerOrAdmin", policy =>
        policy.RequireRole("Admin", "ProjectManager"));
});

// CQRS with MediatR
// CQRS with MediatR - Use built-in registration
builder.Services.AddMediatR(cfg => 
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(CreateProjectCommand).Assembly);
});

// Autofac Container - Simplified (only for repositories)
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(containerBuilder =>
    {
        // Register repositories only
        containerBuilder.RegisterGeneric(typeof(Repository<>))
            .As(typeof(IRepository<>))
            .InstancePerLifetimeScope();
    });

// SignalR
builder.Services.AddSignalR();

// Hangfire for background jobs
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

// Caching
builder.Services.AddMemoryCache();



// Custom Services
builder.Services.AddScoped<ICachingService, CachingService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITaskUpdateHub, SignalRTaskUpdateHub>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<OverdueTasksNotificationJob>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();


// HTTP Context Accessor
builder.Services.AddHttpContextAccessor();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Autofac Container
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(containerBuilder =>
    {
        // Register repositories
        containerBuilder.RegisterGeneric(typeof(Repository<>))
            .As(typeof(IRepository<>))
            .InstancePerLifetimeScope();
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Project Management API v1");
        c.DisplayOperationId();
        c.DisplayRequestDuration();
    });
}

app.UseHttpsRedirection();
app.UseRouting();

// CORS
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

// SignalR
app.MapHub<TaskUpdateHub>("/taskHub");

// Hangfire Dashboard
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});

// Configure recurring job for overdue tasks
RecurringJob.AddOrUpdate<OverdueTasksNotificationJob>(
    "overdue-tasks-notification",
    job => job.SendOverdueTaskNotifications(),
    Cron.Daily(9)); // Run daily at 9 AM

app.MapControllers();

// Database Migration and Seeding
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();

    // Seed initial data
    await SeedInitialData(context);
}

app.Run();

// Seed initial data method
async Task SeedInitialData(ApplicationDbContext context)
{
    if (!context.Users.Any())
    {
        var users = new[]
        {
            new User
            {
                Username = "admin",
                Email = "admin@company.com",
                PasswordHash = PasswordHasher.HashPassword("Admin123!"),
                FirstName = "System",
                LastName = "Administrator",
                Role = UserRole.Admin,
                CreatedBy = "system",
                UpdatedBy = "system"
            },
            new User
            {
                Username = "pmuser",
                Email = "pm@company.com",
                PasswordHash = PasswordHasher.HashPassword("Pm123!"),
                FirstName = "Project",
                LastName = "Manager",
                Role = UserRole.ProjectManager,
                CreatedBy = "system",
                UpdatedBy = "system"
            },
            new User
            {
                Username = "devuser",
                Email = "dev@company.com",
                PasswordHash = PasswordHasher.HashPassword("Dev123!"),
                FirstName = "Developer",
                LastName = "User",
                Role = UserRole.Developer,
                CreatedBy = "system",
                UpdatedBy = "system"
            }
        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Database seeded successfully with 3 users");
    }
    else
    {
        Console.WriteLine("✅ Database already contains data");
    }
}

// Simple Hangfire authorization filter for development
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        return true;
    }
}
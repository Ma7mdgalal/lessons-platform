using System.Text;
using LessonsPlatform.Api.Middlewares;
using LessonsPlatform.Application.Authentication;
using LessonsPlatform.Infrastructure.Authentication;
using LessonsPlatform.Infrastructure.Identity;
using LessonsPlatform.Infrastructure.Extensions;

using LessonsPlatform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddHttpContextAccessor();


// Authentication Services
// builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddInfrastructure(builder.Configuration);

// Add Identity services
builder.Services.AddIdentityServices();

// Add JwtTokenService
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));

// Configure JWT Authentication , Policies and Authorization
builder.Services.AddJwtAuthentication(builder.Configuration)
    .AddAuthorizationPolicies();

// Add DbContext
builder.Services.ConfigureDbContext(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
await app.Services.SeedRolesAsync();
await app.Services.SeedUsersAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

}
app.UseAuthentication();
app.UseAuthorization();

// Custom Middleware
// app.UseMiddleware<RequestTimingMiddleware>();
 app.UseMiddleware<RequestLoggingMiddleware>();

app.MapControllers();

app.Run();

using System;
using LessonsPlatform.Application.Authentication;
using LessonsPlatform.Application.Common;
using LessonsPlatform.Infrastructure.Authentication;
using LessonsPlatform.Infrastructure.Identity;
using LessonsPlatform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LessonsPlatform.Infrastructure.Extensions;

public static class DIExtensions
{

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICourseOwnershipChecker, CourseOwnershipChecker>();
        return services;
    }
}

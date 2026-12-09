public static class PoliciesExtensions
{
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("StudentOnly", p => p.RequireRole("Student"));
            options.AddPolicy("InstructorOnly", p => p.RequireRole("Instructor"));
            options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
            options.AddPolicy("InstructorOrAdmin", p => p.RequireRole("Instructor", "Admin"));
        });

        return services;
    }
}
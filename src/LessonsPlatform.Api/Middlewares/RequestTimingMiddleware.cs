using System;

namespace LessonsPlatform.Api.Middlewares;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    
    public RequestTimingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;

        await _next(context);

        var endTime = DateTime.UtcNow;
        var duration = endTime - startTime;
        Console.WriteLine($"Request to {context.Request.Path} took {duration.TotalMilliseconds} ms.");

    }


}

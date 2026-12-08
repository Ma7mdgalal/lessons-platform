using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LessonsPlatform.Api.Controllers;

[ApiController]
[Route("api/policies-test")]
public class PoliciesTestController : ControllerBase
{
    [HttpGet("student")]
    [Authorize(Policy = "StudentOnly")]
    public IActionResult Student() => Ok(new { area = "student" });

    [HttpGet("instructor")]
    [Authorize(Policy = "InstructorOnly")]
    public IActionResult Instructor() => Ok(new { area = "instructor" });
}

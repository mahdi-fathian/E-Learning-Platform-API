using E_Learning_Platform_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Learning_Platform_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsService _statisticsService;

        public StatisticsController(IStatisticsService statisticsService)
        {
            _statisticsService = statisticsService;
        }

        [HttpGet("dashboard")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var stats = await _statisticsService.GetDashboardStatsAsync();
            return Ok(stats);
        }

        [HttpGet("instructor")]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> GetInstructorStats()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var instructorId))
            {
                return Unauthorized();
            }

            var stats = await _statisticsService.GetInstructorStatsAsync(instructorId);
            return Ok(stats);
        }

        [HttpGet("student")]
        public async Task<IActionResult> GetStudentStats()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var studentId))
            {
                return Unauthorized();
            }

            var stats = await _statisticsService.GetStudentStatsAsync(studentId);
            return Ok(stats);
        }

        [HttpGet("categories")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCategoryStats()
        {
            var stats = await _statisticsService.GetCategoryStatsAsync();
            return Ok(stats);
        }

        [HttpGet("top-courses")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTopCourses(int limit = 10)
        {
            var courses = await _statisticsService.GetTopCoursesAsync(limit);
            return Ok(courses);
        }
    }
}
using E_Learning_Platform_API.DTOS;
using E_Learning_Platform_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Learning_Platform_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProgressController : ControllerBase
    {
        private readonly IProgressService _progressService;

        public ProgressController(IProgressService progressService)
        {
            _progressService = progressService;
        }

        [HttpGet("lesson/{lessonId}")]
        public async Task<IActionResult> GetLessonProgress(int lessonId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized();
            }

            var progress = await _progressService.GetLessonProgressAsync(userId, lessonId);
            if (progress == null)
            {
                return NotFound();
            }
            return Ok(progress);
        }

        [HttpPut("lesson/{lessonId}")]
        public async Task<IActionResult> UpdateLessonProgress(int lessonId, [FromBody] UpdateLessonProgressDto updateDto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized();
            }

            var progress = await _progressService.UpdateLessonProgressAsync(userId, lessonId, updateDto);
            return Ok(progress);
        }

        [HttpPost("lesson/{lessonId}/complete")]
        public async Task<IActionResult> MarkLessonCompleted(int lessonId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized();
            }

            var result = await _progressService.MarkLessonCompletedAsync(userId, lessonId);
            return Ok(new { success = result });
        }

        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetCourseProgress(int courseId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized();
            }

            var progress = await _progressService.GetCourseProgressAsync(userId, courseId);
            if (progress == null)
            {
                return NotFound();
            }
            return Ok(progress);
        }

        [HttpGet("my-courses")]
        public async Task<IActionResult> GetMyCourseProgress()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized();
            }

            var progress = await _progressService.GetUserCourseProgressAsync(userId);
            return Ok(progress);
        }

        [HttpGet("watch-time")]
        public async Task<IActionResult> GetTotalWatchTime()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized();
            }

            var totalSeconds = await _progressService.GetTotalWatchTimeAsync(userId);
            return Ok(new { totalWatchTimeSeconds = totalSeconds });
        }
    }
}
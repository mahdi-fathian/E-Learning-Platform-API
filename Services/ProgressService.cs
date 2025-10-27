using E_Learning_Platform_API.Data;
using E_Learning_Platform_API.DTOS;
using E_Learning_Platform_API.Entities;
using E_Learning_Platform_API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace E_Learning_Platform_API.Services
{
    public class ProgressService : IProgressService
    {
        private readonly IRepository<LessonProgress> _progressRepository;
        private readonly AppDbContext _context;

        public ProgressService(IRepository<LessonProgress> progressRepository, AppDbContext context)
        {
            _progressRepository = progressRepository;
            _context = context;
        }

        public async Task<LessonProgressDto?> GetLessonProgressAsync(int userId, int lessonId)
        {
            var progress = await _context.LessonProgresses
                .Include(lp => lp.User)
                .Include(lp => lp.Lesson)
                .FirstOrDefaultAsync(lp => lp.UserId == userId && lp.LessonId == lessonId);

            if (progress == null) return null;

            return new LessonProgressDto
            {
                Id = progress.Id,
                UserId = progress.UserId,
                UserName = progress.User?.UserName,
                LessonId = progress.LessonId,
                LessonTitle = progress.Lesson?.Title,
                IsCompleted = progress.IsCompleted,
                CompletedAt = progress.CompletedAt,
                WatchTimeSeconds = progress.WatchTimeSeconds,
                LastAccessedAt = progress.LastAccessedAt
            };
        }

        public async Task<LessonProgressDto> UpdateLessonProgressAsync(int userId, int lessonId, UpdateLessonProgressDto updateDto)
        {
            var progress = await _context.LessonProgresses
                .FirstOrDefaultAsync(lp => lp.UserId == userId && lp.LessonId == lessonId);

            if (progress == null)
            {
                progress = new LessonProgress
                {
                    UserId = userId,
                    LessonId = lessonId,
                    IsCompleted = updateDto.IsCompleted ?? false,
                    WatchTimeSeconds = updateDto.WatchTimeSeconds ?? 0,
                    LastAccessedAt = DateTime.UtcNow
                };
                await _progressRepository.AddAsync(progress);
            }
            else
            {
                if (updateDto.IsCompleted.HasValue)
                {
                    progress.IsCompleted = updateDto.IsCompleted.Value;
                    if (updateDto.IsCompleted.Value && !progress.CompletedAt.HasValue)
                        progress.CompletedAt = DateTime.UtcNow;
                }

                if (updateDto.WatchTimeSeconds.HasValue)
                    progress.WatchTimeSeconds = updateDto.WatchTimeSeconds.Value;

                progress.LastAccessedAt = DateTime.UtcNow;
                await _progressRepository.UpdateAsync(progress);
            }

            await _context.SaveChangesAsync();
            return await GetLessonProgressAsync(userId, lessonId) ?? throw new InvalidOperationException("Failed to update progress");
        }

        public async Task<CourseProgressDto?> GetCourseProgressAsync(int userId, int courseId)
        {
            var course = await _context.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null) return null;

            // Check if user is enrolled
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (enrollment == null) return null;

            var lessons = await _context.Lessons
                .Where(l => l.CourseId == courseId)
                .ToListAsync();

            var progressRecords = await _context.LessonProgresses
                .Where(lp => lp.UserId == userId && lessons.Select(l => l.Id).Contains(lp.LessonId))
                .ToListAsync();

            var totalLessons = lessons.Count;
            var completedLessons = progressRecords.Count(lp => lp.IsCompleted);
            var totalWatchTime = progressRecords.Sum(lp => lp.WatchTimeSeconds);
            var lastAccessed = progressRecords.Max(lp => (DateTime?)lp.LastAccessedAt);

            return new CourseProgressDto
            {
                CourseId = courseId,
                CourseTitle = course.Title,
                TotalLessons = totalLessons,
                CompletedLessons = completedLessons,
                ProgressPercentage = totalLessons > 0 ? (completedLessons * 100) / totalLessons : 0,
                TotalWatchTimeSeconds = totalWatchTime,
                LastAccessedAt = lastAccessed
            };
        }

        public async Task<IEnumerable<CourseProgressDto>> GetUserCourseProgressAsync(int userId)
        {
            var enrollments = await _context.Enrollments
                .Where(e => e.UserId == userId)
                .Include(e => e.Course)
                .ToListAsync();

            var progressList = new List<CourseProgressDto>();

            foreach (var enrollment in enrollments)
            {
                var progress = await GetCourseProgressAsync(userId, enrollment.CourseId);
                if (progress != null)
                    progressList.Add(progress);
            }

            return progressList;
        }

        public async Task<bool> MarkLessonCompletedAsync(int userId, int lessonId)
        {
            var updateDto = new UpdateLessonProgressDto { IsCompleted = true };
            await UpdateLessonProgressAsync(userId, lessonId, updateDto);
            return true;
        }

        public async Task<int> GetTotalWatchTimeAsync(int userId)
        {
            return await _context.LessonProgresses
                .Where(lp => lp.UserId == userId)
                .SumAsync(lp => lp.WatchTimeSeconds);
        }
    }
}
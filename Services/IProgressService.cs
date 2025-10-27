using E_Learning_Platform_API.DTOS;

namespace E_Learning_Platform_API.Services
{
    public interface IProgressService
    {
        Task<LessonProgressDto?> GetLessonProgressAsync(int userId, int lessonId);
        Task<LessonProgressDto> UpdateLessonProgressAsync(int userId, int lessonId, UpdateLessonProgressDto updateDto);
        Task<CourseProgressDto?> GetCourseProgressAsync(int userId, int courseId);
        Task<IEnumerable<CourseProgressDto>> GetUserCourseProgressAsync(int userId);
        Task<bool> MarkLessonCompletedAsync(int userId, int lessonId);
        Task<int> GetTotalWatchTimeAsync(int userId);
    }
}
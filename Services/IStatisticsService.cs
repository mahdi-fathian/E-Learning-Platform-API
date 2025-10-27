using E_Learning_Platform_API.DTOS;

namespace E_Learning_Platform_API.Services
{
    public interface IStatisticsService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
        Task<InstructorStatsDto> GetInstructorStatsAsync(int instructorId);
        Task<StudentStatsDto> GetStudentStatsAsync(int studentId);
        Task<IEnumerable<CategoryStatsDto>> GetCategoryStatsAsync();
        Task<IEnumerable<CourseStatsDto>> GetTopCoursesAsync(int limit = 10);
    }
}
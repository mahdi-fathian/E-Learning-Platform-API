using E_Learning_Platform_API.DTOS;

namespace E_Learning_Platform_API.Services
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetAllCoursesAsync();
        Task<CourseDto> GetCourseByIdAsync(int id);
        Task<IEnumerable<CourseDto>> GetCoursesByCategoryAsync(int categoryId);
        Task<IEnumerable<CourseDto>> GetCoursesByInstructorAsync(int instructorId);
        Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto, int instructorId);
        Task<CourseDto> UpdateCourseAsync(int id, UpdateCourseDto updateCourseDto, int instructorId);
        Task<bool> DeleteCourseAsync(int id, int instructorId);
        Task IncrementViewCountAsync(int courseId);
    }
}
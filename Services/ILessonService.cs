using E_Learning_Platform_API.DTOS;

namespace E_Learning_Platform_API.Services
{
    public interface ILessonService
    {
        Task<IEnumerable<LessonDto>> GetLessonsByCourseAsync(int courseId);
        Task<LessonDto?> GetLessonByIdAsync(int id);
        Task<LessonDto> CreateLessonAsync(CreateLessonDto createLessonDto);
        Task<LessonDto?> UpdateLessonAsync(int id, UpdateLessonDto updateLessonDto);
        Task<bool> DeleteLessonAsync(int id);
        Task<bool> ReorderLessonsAsync(int courseId, List<int> lessonIds);
    }
}




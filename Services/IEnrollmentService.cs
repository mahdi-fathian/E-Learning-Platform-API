using E_Learning_Platform_API.DTOS;

namespace E_Learning_Platform_API.Services
{
    public interface IEnrollmentService
    {
        Task<IEnumerable<EnrollmentDto>> GetAllEnrollmentsAsync();
        Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByUserAsync(int userId);
        Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByCourseAsync(int courseId);
        Task<EnrollmentDto> GetEnrollmentByIdAsync(int id);
        Task<EnrollmentDto> EnrollInCourseAsync(CreateEnrollmentDto createEnrollmentDto, int userId);
        Task<EnrollmentDto> UpdateEnrollmentAsync(int id, UpdateEnrollmentDto updateEnrollmentDto, int userId);
        Task<bool> UnenrollFromCourseAsync(int courseId, int userId);
        Task<bool> IsUserEnrolledAsync(int courseId, int userId);
    }
}
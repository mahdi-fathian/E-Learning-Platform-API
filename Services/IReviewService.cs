using E_Learning_Platform_API.DTOS;

namespace E_Learning_Platform_API.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDto>> GetReviewsByCourseAsync(int courseId);
        Task<ReviewDto?> GetReviewByIdAsync(int id);
        Task<ReviewDto?> GetUserReviewForCourseAsync(int userId, int courseId);
        Task<ReviewDto> CreateReviewAsync(CreateReviewDto createReviewDto, int userId);
        Task<ReviewDto?> UpdateReviewAsync(int id, UpdateReviewDto updateReviewDto, int userId);
        Task<bool> DeleteReviewAsync(int id, int userId);
        Task<double> GetAverageRatingForCourseAsync(int courseId);
    }
}
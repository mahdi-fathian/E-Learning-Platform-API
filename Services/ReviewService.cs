using E_Learning_Platform_API.Data;
using E_Learning_Platform_API.DTOS;
using E_Learning_Platform_API.Entities;
using E_Learning_Platform_API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace E_Learning_Platform_API.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IRepository<Review> _reviewRepository;
        private readonly AppDbContext _context;

        public ReviewService(IRepository<Review> reviewRepository, AppDbContext context)
        {
            _reviewRepository = reviewRepository;
            _context = context;
        }

        public async Task<IEnumerable<ReviewDto>> GetReviewsByCourseAsync(int courseId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.CourseId == courseId)
                .Include(r => r.User)
                .Include(r => r.Course)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                UserId = r.UserId,
                UserName = r.User?.UserName,
                CourseId = r.CourseId,
                CourseTitle = r.Course?.Title,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            });
        }

        public async Task<ReviewDto?> GetReviewByIdAsync(int id)
        {
            var review = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Course)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null) return null;

            return new ReviewDto
            {
                Id = review.Id,
                UserId = review.UserId,
                UserName = review.User?.UserName,
                CourseId = review.CourseId,
                CourseTitle = review.Course?.Title,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt
            };
        }

        public async Task<ReviewDto?> GetUserReviewForCourseAsync(int userId, int courseId)
        {
            var review = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Course)
                .FirstOrDefaultAsync(r => r.UserId == userId && r.CourseId == courseId);

            if (review == null) return null;

            return new ReviewDto
            {
                Id = review.Id,
                UserId = review.UserId,
                UserName = review.User?.UserName,
                CourseId = review.CourseId,
                CourseTitle = review.Course?.Title,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt
            };
        }

        public async Task<ReviewDto> CreateReviewAsync(CreateReviewDto createReviewDto, int userId)
        {
            // Check if user already reviewed this course
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.UserId == userId && r.CourseId == createReviewDto.CourseId);

            if (existingReview != null)
                throw new InvalidOperationException("User has already reviewed this course");

            var review = new Review
            {
                UserId = userId,
                CourseId = createReviewDto.CourseId,
                Rating = createReviewDto.Rating,
                Comment = createReviewDto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            await _reviewRepository.AddAsync(review);
            await _context.SaveChangesAsync();

            return await GetReviewByIdAsync(review.Id) ?? throw new InvalidOperationException("Failed to create review");
        }

        public async Task<ReviewDto?> UpdateReviewAsync(int id, UpdateReviewDto updateReviewDto, int userId)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
            if (review == null) return null;

            if (updateReviewDto.Rating.HasValue)
                review.Rating = updateReviewDto.Rating.Value;

            if (updateReviewDto.Comment != null)
                review.Comment = updateReviewDto.Comment;

            review.UpdatedAt = DateTime.UtcNow;

            await _reviewRepository.UpdateAsync(review);
            await _context.SaveChangesAsync();

            return await GetReviewByIdAsync(id);
        }

        public async Task<bool> DeleteReviewAsync(int id, int userId)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
            if (review == null) return false;

            await _reviewRepository.DeleteAsync(id);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<double> GetAverageRatingForCourseAsync(int courseId)
        {
            var average = await _context.Reviews
                .Where(r => r.CourseId == courseId)
                .AverageAsync(r => (double?)r.Rating) ?? 0.0;

            return Math.Round(average, 1);
        }
    }
}
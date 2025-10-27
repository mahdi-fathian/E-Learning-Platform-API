using E_Learning_Platform_API.Data;
using E_Learning_Platform_API.DTOS;
using E_Learning_Platform_API.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_Learning_Platform_API.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly AppDbContext _context;

        public StatisticsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalCourses = await _context.Courses.CountAsync();
            var totalEnrollments = await _context.Enrollments.CountAsync();
            var totalCategories = await _context.Categories.CountAsync();
            var enrollments = await _context.Enrollments
                .Include(e => e.Course)
                .ToListAsync();
            var totalRevenue = enrollments.Sum(e => e.Course?.Price ?? 0);
            var activeEnrollments = await _context.Enrollments
                .CountAsync(e => e.Status == "Active");

            return new DashboardStatsDto
            {
                TotalUsers = totalUsers,
                TotalCourses = totalCourses,
                TotalEnrollments = totalEnrollments,
                TotalCategories = totalCategories,
                TotalRevenue = totalRevenue,
                ActiveEnrollments = activeEnrollments
            };
        }

        public async Task<InstructorStatsDto> GetInstructorStatsAsync(int instructorId)
        {
            var courses = await _context.Courses
                .Where(c => c.InstructorId == instructorId)
                .Include(c => c.Enrollments)
                .ToListAsync();

            var courseIds = courses.Select(c => c.Id).ToList();
            var reviews = await _context.Reviews
                .Where(r => courseIds.Contains(r.CourseId))
                .ToListAsync();

            var totalCourses = courses.Count;
            var totalStudents = courses.SelectMany(c => c.Enrollments).Select(e => e.UserId).Distinct().Count();
            var totalEnrollments = courses.Sum(c => c.Enrollments.Count);
            var totalRevenue = courses.Sum(c => c.Enrollments.Sum(e => c.Price));

            var courseReviews = reviews.GroupBy(r => r.CourseId).ToDictionary(g => g.Key, g => g.ToList());
            var averageRating = courseReviews.Any() && courseReviews.Sum(cr => cr.Value.Count) > 0
                ? courseReviews.Sum(cr => cr.Value.Any() ? cr.Value.Average(r => r.Rating) : 0) / courseReviews.Count(cr => cr.Value.Any())
                : 0;

            var courseStats = courses.Select(c => {
                var courseReviewsList = courseReviews.ContainsKey(c.Id) ? courseReviews[c.Id] : new List<Review>();
                return new CourseStatsDto
                {
                    CourseId = c.Id,
                    CourseTitle = c.Title,
                    EnrollmentCount = c.Enrollments.Count,
                    ViewCount = c.ViewCount,
                    AverageRating = courseReviewsList.Any() ? courseReviewsList.Average(r => r.Rating) : 0,
                    ReviewCount = courseReviewsList.Count,
                    Revenue = c.Enrollments.Sum(e => c.Price)
                };
            });

            return new InstructorStatsDto
            {
                TotalCourses = totalCourses,
                TotalStudents = totalStudents,
                TotalEnrollments = totalEnrollments,
                TotalRevenue = totalRevenue,
                AverageRating = Math.Round(averageRating, 1),
                CourseStats = courseStats.ToList()
            };
        }

        public async Task<StudentStatsDto> GetStudentStatsAsync(int studentId)
        {
            var enrollments = await _context.Enrollments
                .Where(e => e.UserId == studentId)
                .Include(e => e.Course)
                .ToListAsync();

            var enrolledCourses = enrollments.Count;
            var completedCourses = enrollments.Count(e => e.Progress == 100);
            var inProgressCourses = enrollments.Count(e => e.Progress > 0 && e.Progress < 100);

            var totalWatchTime = await _context.LessonProgresses
                .Where(lp => lp.UserId == studentId)
                .SumAsync(lp => lp.WatchTimeSeconds);

            var averageProgress = enrolledCourses > 0
                ? enrollments.Average(e => e.Progress)
                : 0;

            var recentEnrollments = enrollments
                .OrderByDescending(e => e.EnrollmentDate)
                .Take(5)
                .Select(e => new EnrollmentDto
                {
                    Id = e.Id,
                    UserId = e.UserId,
                    CourseId = e.CourseId,
                    CourseTitle = e.Course?.Title,
                    EnrollmentDate = e.EnrollmentDate,
                    Status = e.Status,
                    Progress = e.Progress
                });

            return new StudentStatsDto
            {
                EnrolledCourses = enrolledCourses,
                CompletedCourses = completedCourses,
                InProgressCourses = inProgressCourses,
                TotalWatchTimeHours = totalWatchTime / 3600,
                AverageProgress = (int)Math.Round(averageProgress),
                RecentEnrollments = recentEnrollments.ToList()
            };
        }

        public async Task<IEnumerable<CategoryStatsDto>> GetCategoryStatsAsync()
        {
            var categories = await _context.Categories
                .Include(c => c.Courses)
                .ThenInclude(course => course.Enrollments)
                .ToListAsync();

            return categories.Select(c => new CategoryStatsDto
            {
                CategoryId = c.Id,
                CategoryName = c.Name,
                CourseCount = c.Courses.Count,
                TotalEnrollments = c.Courses.Sum(course => course.Enrollments.Count),
                TotalRevenue = c.Courses.Sum(course => course.Enrollments.Sum(e => course.Price))
            });
        }

        public async Task<IEnumerable<CourseStatsDto>> GetTopCoursesAsync(int limit = 10)
        {
            var courses = await _context.Courses
                .Include(c => c.Enrollments)
                .Include(c => c.Instructor)
                .OrderByDescending(c => c.Enrollments.Count)
                .Take(limit)
                .ToListAsync();

            var courseIds = courses.Select(c => c.Id).ToList();
            var reviews = await _context.Reviews
                .Where(r => courseIds.Contains(r.CourseId))
                .ToListAsync();

            var courseReviews = reviews.GroupBy(r => r.CourseId).ToDictionary(g => g.Key, g => g.ToList());

            return courses.Select(c => {
                var courseReviewsList = courseReviews.ContainsKey(c.Id) ? courseReviews[c.Id] : new List<Review>();
                return new CourseStatsDto
                {
                    CourseId = c.Id,
                    CourseTitle = c.Title,
                    EnrollmentCount = c.Enrollments.Count,
                    ViewCount = c.ViewCount,
                    AverageRating = courseReviewsList.Any() ? courseReviewsList.Average(r => r.Rating) : 0,
                    ReviewCount = courseReviewsList.Count,
                    Revenue = c.Enrollments.Sum(e => c.Price)
                };
            });
        }
    }
}
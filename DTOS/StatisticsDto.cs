using System.Collections.Generic;

namespace E_Learning_Platform_API.DTOS
{
    public class DashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollments { get; set; }
        public int TotalCategories { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ActiveEnrollments { get; set; }
    }

    public class InstructorStatsDto
    {
        public int TotalCourses { get; set; }
        public int TotalStudents { get; set; }
        public int TotalEnrollments { get; set; }
        public decimal TotalRevenue { get; set; }
        public double AverageRating { get; set; }
        public List<CourseStatsDto> CourseStats { get; set; } = new();
    }

    public class CourseStatsDto
    {
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public int EnrollmentCount { get; set; }
        public int ViewCount { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public decimal Revenue { get; set; }
    }

    public class StudentStatsDto
    {
        public int EnrolledCourses { get; set; }
        public int CompletedCourses { get; set; }
        public int InProgressCourses { get; set; }
        public int TotalWatchTimeHours { get; set; }
        public double AverageProgress { get; set; }
        public List<EnrollmentDto> RecentEnrollments { get; set; } = new();
    }

    public class CategoryStatsDto
    {
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int CourseCount { get; set; }
        public int TotalEnrollments { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
using System;
using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.DTOS
{
    public class LessonProgressDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public string? UserName { get; set; }

        public int LessonId { get; set; }
        public string? LessonTitle { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime? CompletedAt { get; set; }

        public int WatchTimeSeconds { get; set; }

        public DateTime LastAccessedAt { get; set; }
    }

    public class UpdateLessonProgressDto
    {
        public bool? IsCompleted { get; set; }

        public int? WatchTimeSeconds { get; set; }
    }

    public class CourseProgressDto
    {
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }

        public int TotalLessons { get; set; }
        public int CompletedLessons { get; set; }
        public int ProgressPercentage { get; set; }

        public int TotalWatchTimeSeconds { get; set; }
        public DateTime? LastAccessedAt { get; set; }
    }
}
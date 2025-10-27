using System;
using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.DTOS
{
    public class NotificationDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(1000)]
        public required string Message { get; set; }

        [MaxLength(50)]
        public string Type { get; set; } = "General";

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ReadAt { get; set; }

        public int? CourseId { get; set; }
        public string? CourseTitle { get; set; }

        public int? EnrollmentId { get; set; }
    }

    public class CreateNotificationDto
    {
        [Required]
        public int UserId { get; set; }

        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(1000)]
        public required string Message { get; set; }

        [MaxLength(50)]
        public string Type { get; set; } = "General";

        public int? CourseId { get; set; }

        public int? EnrollmentId { get; set; }
    }

    public class UpdateNotificationDto
    {
        public bool? IsRead { get; set; }
    }
}
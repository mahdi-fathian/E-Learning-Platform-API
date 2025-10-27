using System;
using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.Entities
{
    public class Notification : IEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(1000)]
        public required string Message { get; set; }

        [MaxLength(50)]
        public string Type { get; set; } = "General"; // General, Course, Enrollment, System

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ReadAt { get; set; }

        // Optional reference to related entity
        public int? CourseId { get; set; }
        public Course? Course { get; set; }

        public int? EnrollmentId { get; set; }
        public Enrollment? Enrollment { get; set; }
    }
}
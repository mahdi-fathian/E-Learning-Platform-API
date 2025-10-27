using System;
using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.Entities
{
    public class LessonProgress : IEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required]
        public int LessonId { get; set; }
        public Lesson? Lesson { get; set; }

        public bool IsCompleted { get; set; } = false;

        public DateTime? CompletedAt { get; set; }

        public int WatchTimeSeconds { get; set; } = 0;

        public DateTime LastAccessedAt { get; set; } = DateTime.UtcNow;
    }
}
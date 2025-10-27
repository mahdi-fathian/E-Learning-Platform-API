using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.Entities
{
    public class Lesson : IEntity
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(2000)]
        public required string Content { get; set; }

        [Required]
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public int Order { get; set; }

        [MaxLength(500)]
        public string? VideoUrl { get; set; }

        [MaxLength(500)]
        public string? AttachmentUrl { get; set; }

        public int DurationMinutes { get; set; } = 0;

        public List<LessonProgress> Progresses { get; set; } = new();
    }
}
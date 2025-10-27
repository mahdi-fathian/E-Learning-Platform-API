using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.DTOS
{
    public class LessonDto
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(2000)]
        public required string Content { get; set; }

        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }

        public int Order { get; set; }

        [MaxLength(500)]
        public string? VideoUrl { get; set; }

        [MaxLength(500)]
        public string? AttachmentUrl { get; set; }

        public int DurationMinutes { get; set; }

        public bool IsCompleted { get; set; } = false;
    }

    public class CreateLessonDto
    {
        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(2000)]
        public required string Content { get; set; }

        [Required]
        public int CourseId { get; set; }

        public int Order { get; set; }

        [MaxLength(500)]
        public string? VideoUrl { get; set; }

        [MaxLength(500)]
        public string? AttachmentUrl { get; set; }

        public int DurationMinutes { get; set; } = 0;
    }

    public class UpdateLessonDto
    {
        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(2000)]
        public required string Content { get; set; }

        public int Order { get; set; }

        [MaxLength(500)]
        public string? VideoUrl { get; set; }

        [MaxLength(500)]
        public string? AttachmentUrl { get; set; }

        public int DurationMinutes { get; set; }
    }
}
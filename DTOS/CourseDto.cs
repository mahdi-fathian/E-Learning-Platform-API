using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.DTOS
{
    public class CourseDto
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(1000)]
        public required string Description { get; set; }

        [Range(0, 999999)]
        public required decimal Price { get; set; }

        public int InstructorId { get; set; }
        public string? InstructorName { get; set; }

        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }

        public int ViewCount { get; set; }
        public int EnrollmentCount { get; set; }
    }

    public class CreateCourseDto
    {
        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(1000)]
        public required string Description { get; set; }

        [Range(0, 999999)]
        public required decimal Price { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }

    public class UpdateCourseDto
    {
        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(1000)]
        public required string Description { get; set; }

        [Range(0, 999999)]
        public required decimal Price { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}
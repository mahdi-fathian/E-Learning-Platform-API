using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.Entities
{
    public class Course : IEntity
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public required string Title { get; set; }

        [Required, MaxLength(1000)]
        public required string Description { get; set; }

        [Range(0, 999999)]
        public required decimal Price { get; set; }

        [Required]
        public int InstructorId { get; set; }
        public User? Instructor { get; set; }

        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public List<Enrollment> Enrollments { get; set; } = new();

        public int ViewCount { get; set; } = 0;
    }
}















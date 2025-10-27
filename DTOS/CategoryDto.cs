using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.DTOS
{
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public required string Name { get; set; }

        public int CourseCount { get; set; }
    }

    public class CreateCategoryDto
    {
        [Required, MaxLength(100)]
        public required string Name { get; set; }
    }

    public class UpdateCategoryDto
    {
        [Required, MaxLength(100)]
        public required string Name { get; set; }
    }
}
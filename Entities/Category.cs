using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.Entities
{
    public class Category : IEntity
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public required string Name { get; set; }

        public List<Course> Courses { get; set; } = new();
    }
}


























using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;

namespace E_Learning_Platform_API.Entities
{
    public class User : IdentityUser<int>, IEntity
    {
        [Required, MaxLength(50)]
        public required string Role { get; set; }

        public List<Enrollment> Enrollments { get; set; } = new();


        public List<Course> CreatedCourses { get; set; } = new();
    }
}



















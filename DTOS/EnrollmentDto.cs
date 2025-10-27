using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.DTOS
{
    public class EnrollmentDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public string? UserName { get; set; }

        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }

        public DateTime EnrollmentDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Active";

        [Range(0, 100)]
        public int Progress { get; set; } = 0;
    }

    public class CreateEnrollmentDto
    {
        [Required]
        public int CourseId { get; set; }
    }

    public class UpdateEnrollmentDto
    {
        [MaxLength(50)]
        public string Status { get; set; }

        [Range(0, 100)]
        public int Progress { get; set; }
    }
}
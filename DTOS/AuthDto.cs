using System.ComponentModel.DataAnnotations;

namespace E_Learning_Platform_API.DTOS
{
    public class LoginDto
    {
        [Required, EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }
    }

    public class RegisterDto
    {
        [Required, MaxLength(100)]
        public required string Username { get; set; }

        [Required, EmailAddress, MaxLength(200)]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

        [Required, MaxLength(50)]
        public required string Role { get; set; } = "Student";
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
        public UserDto User { get; set; } = new();
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
using RaceDay.API.Data;
using System.ComponentModel.DataAnnotations;

namespace RaceDay.API.Dtos
{
    public class UserDto
    {
        public int UserID { get; set; }

        [Required][MaxLength(50)]
        public string Firstname { get; set; } = string.Empty;

        [Required][MaxLength(50)]
        public string Lastname { get; set; } = string.Empty;

        [Required][EmailAddress][MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        //--- Registration, but ignored for Profile Updates
        [MinLength(6)] public string? Password { get; set; }
        [Required] public UserRole Role { get; set; }

        [MaxLength(15)] public string? PhoneNumber { get; set; }
        public DateTime DateRegistered { get; set; }

        public string? ProfileURL { get; set; }
    }

    public class LoginDto
    {
        public string Firstname { get; set; } = string.Empty;

        [Required][EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required] public string Password { get; set; } = string.Empty;
    }
}
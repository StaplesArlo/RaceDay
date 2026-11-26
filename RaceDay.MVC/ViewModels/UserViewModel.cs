using RaceDay.API.Dtos;
using System.ComponentModel.DataAnnotations;

namespace RaceDay.MVC.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [MaxLength(50)]
        public string Firstname { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Lastname { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public int Role { get; set; } // 1 = Organiser, 2 = Participant

        [MaxLength(15)]
        [Display(Name = "Phone Number")]

        public string? PhoneNumber { get; set; }
    }

    public class LoginViewModel
    {
        public string Firstname { get; set; } = string.Empty;

        [Required] [EmailAddress] public string Email { get; set; } = string.Empty;

        [Required]  public string Password { get; set; } = string.Empty;
    }

    public class ProfileViewModel
    {
        public int UserID { get; set; }

        [Required] [MaxLength(50)]
        public string Firstname { get; set; } = string.Empty;
        [Required] [MaxLength(50)]
        public string Lastname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Role { get; set; }
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }
        public DateTime DateRegistered { get; set; }

        [Display(Name = "Profile Picture URL")]
        public string? ProfileURL { get; set; }
    }

    public class LoginResponse
    {
        public string Firstname { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
        public UserDto User { get; set; } = new();
    }

    
}
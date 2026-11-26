using RaceDay.API.Data;
using System.ComponentModel.DataAnnotations;

namespace RaceDay.MVC.ViewModels
{
    public class EventViewModel
    {
        public int EventID { get; set; }
        public int OrganiserID { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Event Name")]
        public string EventName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Event Date")]
        public DateOnly EventDate { get; set; }

        [Required]
        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Distance { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Event Type")]
        public int EventType { get; set; }

        public string? BannerURL { get; set; }
        public DateTime CreatedDate { get; set; }

        //=== Display Purposes ===//
        public List<CategoryViewModel> Categories { get; set; } = new();
    }

    public class CategoryViewModel
    {
        public int CategoryID { get; set; }
        public int EventID { get; set; }

        [Required]
        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }
        public int? MaxParticipants { get; set; }
    }

    public class EnrolmentViewModel
    {
        public int EnrolmentID { get; set; }
        public int ParticipantID { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string ParticipantEmail { get; set; } = string.Empty;
        public int EventID { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateOnly EventDate { get; set; }

        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public DateTime EnrolmentDate { get; set; }
        public EnrolmentStatus Status { get; set; } 
    }

    public class ResultViewModel
    {
        public int ResultID { get; set; }
        public int EnrolmentID { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateOnly EventDate { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        [Display(Name = "Finish Time")]
        public TimeOnly FinishTime { get; set; }

        [Display(Name = "Position")]
        public int FinishingPosition { get; set; }
    }
}
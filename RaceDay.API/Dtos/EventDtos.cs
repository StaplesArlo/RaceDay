using RaceDay.API.Data;
using System.ComponentModel.DataAnnotations;

namespace RaceDay.API.Dtos
{
    // ==========================================
    // EVENTS
    // ==========================================
    public class EventDto
    {
        public int EventID { get; set; }
        public int OrganiserID { get; set; }

        [Required][MaxLength(100)]
        public string EventName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        [Required]
        public DateOnly EventDate { get; set; }

        [Required] [MaxLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required][MaxLength(50)]
        public string Distance { get; set; } = string.Empty;

        [Required] public EventType EventType { get; set; }

        [MaxLength(500)]
        public string? BannerURL { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // ================ API Can Send Events w/ Categories =======================
        public List<CategoryDto> Categories { get; set; } = [];
    }

    // ================ CATEGORIES =======================
    public class CategoryDto
    {
        public int CategoryID { get; set; }
        public int EventID { get; set; }

        [Required][MaxLength(50)]
        public string CategoryName { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Description { get; set; }

        [Range(1, int.MaxValue)]
        public int? MaxParticipants { get; set; }
    }

    // =================== ENROLMENTS =====================
    public class EnrolmentDto
    {
        public int EnrolmentID { get; set; }
        public int ParticipantID { get; set; }

        [Required] public int EventID { get; set; }

        [Required] public int CategoryID { get; set; }

        public DateTime EnrolmentDate { get; set; } = DateTime.Now;

        [Required] public EnrolmentStatus Status { get; set; } = EnrolmentStatus.Pending;

        //=== EXTRA FIELDS FOR FRONTEND ===//
        public string ParticipantName { get; set; } = string.Empty;
        public string ParticipantEmail { get; set; } = string.Empty;
        public string EventName { get; set; } = string.Empty;
        public DateOnly EventDate { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    // ================= RESULTS ====================//
    public class ResultDto
    {
        public int ResultID { get; set; }

        [Required] public int EnrolmentID { get; set; }

        [Required] public TimeOnly FinishTime { get; set; }

        [Required] [Range(1, int.MaxValue)]
        public int FinishingPosition { get; set; }

        //=== EXTRA FIELDS FOR FRONTEND ===//
        public string EventName { get; set; } = string.Empty;
        public DateOnly EventDate { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
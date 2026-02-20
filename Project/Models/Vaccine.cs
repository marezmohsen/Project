using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class Vaccine
    {
        [Key]
        public int VaccineId { get; set; }

        [Required(ErrorMessage = "Vaccine name is required")]
        [StringLength(100, ErrorMessage = "Vaccine name cannot exceed 100 characters")]
        public string VaccineName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(1, 10, ErrorMessage = "Doses count must be between 1 and 10")]
        public int DosesCount { get; set; }

        [StringLength(500)]
        public string? SideEffects { get; set; }

        [Range(0, 365, ErrorMessage = "Max delay days must be between 0 and 365")]
        public int? MaxDelayDays { get; set; }

        [Range(0, 7300, ErrorMessage = "Age in days must be between 0 and 7300 (20 years)")]
        public int? AgeInDays { get; set; }

        // Navigation property
        public ICollection<ChildVaccineSchedule> ChildVaccineSchedules { get; set; } = new List<ChildVaccineSchedule>();
    }
}

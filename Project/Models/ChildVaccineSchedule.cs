using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Models.Enums;

namespace Project.Models
{
    public class ChildVaccineSchedule
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(Child))]
        public int ChildId { get; set; }

        [Required]
        [ForeignKey(nameof(Vaccine))]
        public int VaccineId { get; set; }

        [Required]
        [Range(1, 10, ErrorMessage = "Dose number must be between 1 and 10")]
        public int DoseNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? TakenDate { get; set; }

        [Required]
        public VaccineStatus Status { get; set; } = VaccineStatus.Pending;

        // Navigation properties
        public Child Child { get; set; } = null!;
        public Vaccine Vaccine { get; set; } = null!;
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Models.Enums;

namespace Project.Models
{
    public class Child
    {
        [Key]
        public int ChildId { get; set; }

        [Required]
        [ForeignKey(nameof(Parent))]
        public int ParentId { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Birth date is required")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Required]
        public Gender Gender { get; set; }

        // Navigation properties
        public Parent Parent { get; set; } = null!;
        public ICollection<Measurement> Measurements { get; set; } = new List<Measurement>();
        public ICollection<ChildVaccineSchedule> ChildVaccineSchedules { get; set; } = new List<ChildVaccineSchedule>();
    }
}

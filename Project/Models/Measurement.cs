using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class Measurement
    {
        [Key]
        public int MeasurementId { get; set; }

        [Required]
        [ForeignKey(nameof(Child))]
        public int ChildId { get; set; }

        [Required(ErrorMessage = "Weight is required")]
        [Range(0.5, 200, ErrorMessage = "Weight must be between 0.5 and 200 kg")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Weight { get; set; }

        [Required(ErrorMessage = "Height is required")]
        [Range(30, 250, ErrorMessage = "Height must be between 30 and 250 cm")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Height { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        // Navigation property
        public Child Child { get; set; } = null!;
    }
}

using Project.Models;

namespace Project.ViewModels
{
    public class ChildDetailsViewModel
    {
        public Child Child { get; set; } = null!;
        public List<ChildVaccineSchedule> VaccinationSchedules { get; set; } = new List<ChildVaccineSchedule>();
        public List<Measurement> Measurements { get; set; } = new List<Measurement>();
    }
}

using Project.Models;

namespace Project.ViewModels
{
    public class DashboardViewModel
    {
        public Parent Parent { get; set; } = null!;
        public List<Child> Children { get; set; } = new List<Child>();
    }
}

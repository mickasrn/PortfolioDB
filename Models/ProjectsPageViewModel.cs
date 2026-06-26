namespace SorianoPortfolio.Models
{
    // Groups the two reads the Work page needs so the controller can pass
    // a single strongly typed object to the view.
    public class ProjectsPageViewModel
    {
        public List<Project> Projects { get; set; } = new();
        public List<Skill> Skills { get; set; } = new();
    }
}

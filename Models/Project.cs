using System.ComponentModel.DataAnnotations;

namespace SorianoPortfolio.Models
{
    // Represents one entry under "Leadership & Activities" -- now backed by
    // a real MySQL table instead of being hard-coded in a view.
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(80)]
        [Display(Name = "Project Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [StringLength(60)]
        [Display(Name = "Category")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role(s) are required.")]
        [StringLength(150)]
        [Display(Name = "Role(s)")]
        public string Roles { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date range is required.")]
        [StringLength(60)]
        [Display(Name = "Date Range")]
        public string DateRange { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(600)]
        public string Description { get; set; } = string.Empty;
    }
}

using System.ComponentModel.DataAnnotations;

namespace SorianoPortfolio.Models
{
    // A skill/interest pill shown on the Work page. "Type" only controls
    // which pill style is used (lead / code / general).
    public class Skill
    {
        public int Id { get; set; }

        [Required]
        [StringLength(60)]
        public string Name { get; set; } = string.Empty;

        [StringLength(20)]
        public string Type { get; set; } = "general";
    }
}

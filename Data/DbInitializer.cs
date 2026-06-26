using SorianoPortfolio.Models;

namespace SorianoPortfolio.Data
{
    // Seeds the two activities already on the CV plus the skills list, so
    // the database isn't empty the first time the app runs.
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (!context.Projects.Any())
            {
                context.Projects.AddRange(
                    new Project
                    {
                        Title = "Aerial Wars",
                        Category = "Web Game Application",
                        Roles = "Technical Designer (UI/UX) · Business Analyst",
                        DateRange = "March 2023 – 2024",
                        Description = "Worked on the interface design and the requirements side of a " +
                                      "browser-based game project — shaping screens for the design team " +
                                      "while documenting the features the build needed to support."
                    },
                    new Project
                    {
                        Title = "stock MOTO",
                        Category = "Desktop Application",
                        Roles = "Backend Developer · Technical Designer (UI/UX)",
                        DateRange = "June 2025",
                        Description = "Inventory management and stock monitoring system. Contributed on " +
                                      "both ends — backend support for tracking stock data and the " +
                                      "interface design for how that data is viewed and managed."
                    }
                );
            }

            if (!context.Skills.Any())
            {
                context.Skills.AddRange(
                    new Skill { Name = "UI/UX Design", Type = "lead" },
                    new Skill { Name = "Business Analysis", Type = "lead" },
                    new Skill { Name = "Information Management", Type = "general" },
                    new Skill { Name = "Collaboration", Type = "general" },
                    new Skill { Name = "C Language", Type = "code" },
                    new Skill { Name = "Python Language", Type = "code" }
                );
            }

            context.SaveChanges();
        }
    }
}

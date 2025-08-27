using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TastyTable2.Models; // <-- Namespace where RecipeCategory is defined

namespace TastyTable2.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<RecipeCategory> RecipeCategories { get; set; }
        public DbSet<Recipe> Recipes { get; set; }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; } // ✅ Only if you really need it (usually not needed)

        // You can also add:
        // public DbSet<Recipe> Recipes { get; set; }
    }
}


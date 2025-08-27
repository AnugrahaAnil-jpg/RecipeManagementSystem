using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TastyTable2.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Ingredients { get; set; }

        [Required]
        public string Instructions { get; set; }

        public string? ImageUrl { get; set; }


        [Required]
        [Display(Name = "Recipe Category")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public RecipeCategory Category { get; set; }

        

        public bool IsApproved { get; set; } = false; // for admin approval later

        //public string UserId { get; set; }

        public string? UserId { get; set; }  // FK column

        

    }
}

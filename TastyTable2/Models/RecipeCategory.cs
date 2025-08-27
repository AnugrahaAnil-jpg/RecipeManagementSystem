//using System.ComponentModel.DataAnnotations;

//namespace TastyTable2.Models
//{
//    public class RecipeCategory
//    {
//            public int Id { get; set; }

//            [Required]
//            public string Name { get; set; }

//            [Required]
//            public string ImageUrl { get; set; }

//    }
//}

using System.ComponentModel.DataAnnotations;

namespace TastyTable2.Models
{
    public class RecipeCategory
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; } = string.Empty;
    }
} 

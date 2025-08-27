//using Microsoft.EntityFrameworkCore;
//using TastyTable2.Data;
//using TastyTable2.Models;

//namespace TastyTable2.Services
//{
//    public class RecipeService
//    {
//        private readonly ApplicationDbContext _db;

//        public RecipeService(ApplicationDbContext db)
//        {
//            _db = db;
//        }

//        public async Task AddRecipeAsync(Recipe recipe)
//        {
//            _db.Recipes.Add(recipe);
//            await _db.SaveChangesAsync();
//        }

//        public async Task<List<RecipeCategory>> GetCategoriesAsync()
//        {
//            return await _db.RecipeCategories.ToListAsync();
//        }

//        public async Task<List<Recipe>> GetRecipesByCategoryIdAsync(int categoryId)
//        {
//            return await _db.Recipes
//                .Where(r => r.CategoryId == categoryId)
//                .ToListAsync();
//        }



//public async Task<Recipe?> GetRecipeByIdAsync(int id)
//{
//    return await _db.Recipes
//        .Include(r => r.Category)
//        .FirstOrDefaultAsync(r => r.Id == id);
//}
//public async Task<Recipe> GetRecipeByIdAsync(int id)
//{
//    return await _db.Recipes.Include(r => r.Category).FirstOrDefaultAsync(r => r.Id == id);
//}


//        public async Task<Recipe> GetRecipeByIdAsync(int id)
//        {
//            return await _context.Recipes
//                .Include(r => r.Category)
//                .FirstOrDefaultAsync(r => r.Id == id);
//        }


//    }
//}


using Microsoft.EntityFrameworkCore;
using TastyTable2.Data;
using TastyTable2.Models;

namespace TastyTable2.Services
{
    public class RecipeService
    {
        private readonly ApplicationDbContext _db;

        public RecipeService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddRecipeAsync(Recipe recipe)
        {
            _db.Recipes.Add(recipe);
            await _db.SaveChangesAsync();
        }

        public async Task<List<RecipeCategory>> GetCategoriesAsync()
        {
            return await _db.RecipeCategories.ToListAsync();
        }

        public async Task<List<Recipe>> GetRecipesByCategoryIdAsync(int categoryId)
        {
            return await _db.Recipes
                .Where(r => r.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<Recipe> GetRecipeByIdAsync(int id)
        {
            return await _db.Recipes
                .Include(r => r.Category)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Recipe>> GetRecipesByUserIdAsync(string userId)
        {
            return await _db.Recipes
                .Where(r => r.UserId == userId)
                .Include(r => r.Category)
                .ToListAsync();
        }
        public async Task UpdateRecipeAsync(Recipe updatedRecipe)
        {
            var recipe = await _db.Recipes.FindAsync(updatedRecipe.Id);
            if (recipe != null)
            {
                recipe.Title = updatedRecipe.Title;
                recipe.Description = updatedRecipe.Description;
                recipe.Ingredients = updatedRecipe.Ingredients;
                recipe.Instructions = updatedRecipe.Instructions;
                recipe.ImageUrl = updatedRecipe.ImageUrl;
                recipe.CategoryId = updatedRecipe.CategoryId;

                await _db.SaveChangesAsync();
            }
        }

        public async Task DeleteRecipeAsync(int recipeId)
        {
            var recipe = await _db.Recipes.FindAsync(recipeId);
            if (recipe != null)
            {
                _db.Recipes.Remove(recipe);
                await _db.SaveChangesAsync();
            }
        }






    }
}

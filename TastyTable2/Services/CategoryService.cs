//using Microsoft.EntityFrameworkCore;
//using TastyTable2.Data;
//using TastyTable2.Models;

//namespace TastyTable2.Services
//{
//    public class CategoryService
//    {
//        private readonly ApplicationDbContext _db;

//        public CategoryService(ApplicationDbContext db)
//        {
//            _db = db;
//        }

//        public async Task AddCategoryAsync(RecipeCategory category)
//        {
//            _db.RecipeCategories.Add(category);
//            await _db.SaveChangesAsync();
//        }

//        public async Task<List<RecipeCategory>> GetAllCategoriesAsync()
//        {
//            return await _db.RecipeCategories.ToListAsync();
//        }

//        // Add more methods here later (e.g. Update, Delete, GetById)
//    }
//}

using Microsoft.EntityFrameworkCore;
using TastyTable2.Data;
using TastyTable2.Models;

namespace TastyTable2.Services
{
    public class CategoryService
    {
        private readonly ApplicationDbContext _db;

        public CategoryService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddCategoryAsync(RecipeCategory category)
        {
            _db.RecipeCategories.Add(category);
            await _db.SaveChangesAsync();
        }

        public async Task<List<RecipeCategory>> GetAllCategoriesAsync()
        {
            return await _db.RecipeCategories.ToListAsync();
        }

        public async Task<RecipeCategory?> GetCategoryByIdAsync(int id)
        {
            return await _db.RecipeCategories.FindAsync(id);
        }

        public async Task<List<RecipeCategory>> GetCategoriesAsync()
        {
            return await _db.RecipeCategories.ToListAsync();
        }

        public async Task UpdateCategoryAsync(RecipeCategory category)
        {
            _db.RecipeCategories.Update(category);
            await _db.SaveChangesAsync();
        }


    }
}

using BookStoreWepApp.Interfaces.Repositories;
using BookStoreWepApp.StoreDataModels.EntitiesModels;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PracticeWebApp.DataBase;

namespace BookStoreWepApp.StoreRepositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //Get all Category
        public async Task<IEnumerable<CategoryModel>> GetAllCategoriesAsync()
        {
            return await _context.Category.ToListAsync();
        }
        //Get books with same category
        public async Task<CategoryModel?> GetBookWithCategoryAsync(int CategoryId)
        {
            return await _context.Category
        .Include(c => c.Books)
            .ThenInclude(b => b.Author)
        .FirstOrDefaultAsync(c => c.CategoryId == CategoryId);
        }

       //Get category with category ID
       public async Task<CategoryModel?> GetByIdAsync(int CategoryId)
        {
            return await _context.Category.FirstOrDefaultAsync(b => b.CategoryId == CategoryId);

           
        }
        //Add new category
        public async Task<CategoryModel> AddAsync(CategoryModel NewCategory)
        {
            await _context.Category.AddAsync(NewCategory);
            await _context.SaveChangesAsync();

            await _context.Entry(NewCategory).Collection(c => c.Books).LoadAsync();
            
            return NewCategory;
        }
        //Update existing category
        public async Task UpdateAsync(CategoryModel UpdateCategory)
        {
            _context.Category.Update(UpdateCategory);
            await _context.SaveChangesAsync();
        }
        //Delete Category
        public async Task DeleteAsync(CategoryModel DeleteCategory)
        {
            _context.Category.Remove(DeleteCategory);
            await _context.SaveChangesAsync();
        }
        //check existence
        public async Task<bool> ExistAsync(int CategoryId)
        {
            return await _context.Category.AnyAsync(c => c.CategoryId == CategoryId);
        }

        public async Task<bool> ExistByNameAsync(string CategoryName)
        {
            return await _context.Category.AnyAsync(c => c.CategoryName == CategoryName);
        }
    }

}

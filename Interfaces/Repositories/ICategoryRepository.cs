using BookStoreWepApp.StoreDataModels.EntitiesModels;

namespace BookStoreWepApp.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<CategoryModel>> GetAllCategoriesAsync();
        Task<CategoryModel> GetBookWithCategoryAsync(int CategoryId);
        Task<CategoryModel> GetByIdAsync(int CategoryId);
        Task<CategoryModel> AddAsync (CategoryModel NewCategory);
        Task UpdateAsync (CategoryModel UpdateCategory);
        Task DeleteAsync (CategoryModel DeleteCategory);
        Task<bool> ExistAsync (int CategoryId);
        Task<bool> ExistByNameAsync (string CategoryName);
       
    }
}

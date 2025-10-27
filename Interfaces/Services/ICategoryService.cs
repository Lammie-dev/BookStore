using BookStoreWepApp.StoreDataModels;
using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;
using BookStoreWepApp.StoreDataModels.EntitiesModels;

namespace BookStoreWepApp.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponse>> GetAllCategoryAsync();
        Task<IEnumerable<BookResponse>> GetBooksWithCategoryAsync(int CategoryId);
        Task<CategoryResponse> GetCategoryByIdAsync(int CategoryId);
        Task<CategoryResponse> AddCategoryAsync(CategoryRequest NewCategory);
        Task<CategoryResponse> UpdateCategoryAsync(int CategoryId, CategoryRequest UpdateCategory);
        Task<bool> DeleteCategoryAsync(int CategoryId);
    }
}

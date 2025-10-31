using BookStoreWepApp.Interfaces.Repositories;
using BookStoreWepApp.Interfaces.Repostories;
using BookStoreWepApp.Interfaces.Services;
using BookStoreWepApp.StoreDataModels;
using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;
using BookStoreWepApp.StoreDataModels.EntitiesModels;
using BookStoreWepApp.StoreRepositories;

namespace BookStoreWepApp.StoreServices
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IBookRepository _bookRepository;
        
        public CategoryService(ICategoryRepository categoryRepository, IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
            _categoryRepository = categoryRepository;
        }

        //Get all category
        public async Task<IEnumerable<CategoryResponse>> GetAllCategoryAsync()
        {
            var category = await _categoryRepository.GetAllCategoriesAsync();
            return category.Select(c => new CategoryResponse
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                CategoryDescription = c.CategoryDescription,
            }
                ).ToList();

        }


        //Get Category by Id
        public async Task<CategoryResponse> GetCategoryByIdAsync(int CategoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(CategoryId);
            if (category == null)
                return null;
            return new CategoryResponse
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CategoryDescription = category.CategoryDescription
            };
        }

        //Get All Books under a category
        public async Task<IEnumerable<BookResponse>> GetBooksWithCategoryAsync(int CategoryId)
        {
            var GetCategory = await _categoryRepository.GetBookWithCategoryAsync(CategoryId);
            if (GetCategory == null)
                return Enumerable.Empty<BookResponse>();

            return GetCategory.Books.Select(getBooks => new BookResponse
            {
                CategoryId = getBooks.CategoryId,
                CategoryName= getBooks.Category?.CategoryName ?? "Unnamed category.",
                BookId = getBooks.BookId,
                Title = getBooks.Title,
                ISBN = getBooks.ISBN,
                AuthorName =getBooks.Author != null ? $"{getBooks.Author.FirstName} {getBooks.Author.LastName}" : "Unknown Author",
                Price = getBooks.Price,
                PublishedYear = getBooks.PublishedYear,
               
              
            }).ToList();
        }

        //Add new category
        public async Task<CategoryResponse> AddCategoryAsync(CategoryRequest NewCategory)
        {
            var categoryExist = await _categoryRepository.ExistByNameAsync(NewCategory.CategoryName);
                if (categoryExist)
                return null;
            var AddCategory = new CategoryModel
            {
                CategoryName = NewCategory.CategoryName,
                CategoryDescription = NewCategory.CategoryDescription

            };

var createCategory = await _categoryRepository.AddAsync(AddCategory);
            if (createCategory == null)
                return null;
            return new CategoryResponse

            {
                CategoryId = createCategory.CategoryId,
                CategoryName = createCategory.CategoryName,
                CategoryDescription = createCategory.CategoryDescription
            };
        }

        //Update Category
        public async Task<CategoryResponse> UpdateCategoryAsync(int  CategoryId, CategoryRequest UpdateCategory)
        {
            var UpdatedCategory = await _categoryRepository.GetByIdAsync(CategoryId);
            if (UpdatedCategory == null)
                return null;
           
            UpdatedCategory.CategoryName = UpdateCategory.CategoryName;
            UpdatedCategory.CategoryDescription = UpdateCategory.CategoryDescription;

            
            await _categoryRepository.UpdateAsync(UpdatedCategory);
            return new CategoryResponse
            {
                CategoryId = UpdatedCategory.CategoryId,
                CategoryName = UpdatedCategory.CategoryName,
                CategoryDescription = UpdatedCategory.CategoryDescription
            };



        }

        //Delete Category
        public async Task<bool> DeleteCategoryAsync(int CategoryId)
        {
            var Delete = await _categoryRepository.GetByIdAsync(CategoryId);
            if (Delete == null) return false;
            await _categoryRepository.DeleteAsync(Delete);
            return true;
           
        }
    }
}

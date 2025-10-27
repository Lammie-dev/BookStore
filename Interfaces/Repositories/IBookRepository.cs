using BookStoreWepApp.StoreDataModels;
using BookStoreWepApp.StoreDataModels.EntitiesModels;

namespace BookStoreWepApp.Interfaces.Repostories
{
    public interface IBookRepository
    {
        //get all books
        Task<IEnumerable<BookTableModel>> GetAllAsync();
        //Get a book by Id
        Task<BookTableModel> GetByIdAsync(int BookId);
        //Add a new book to database
        Task<BookTableModel> AddAsync(BookTableModel CreateBook);
        //Update existing book
        Task UpdateAsync(BookTableModel updateBook);
        //Delete Book from the database
        Task DeleteAsync(BookTableModel BookId);

        //By Author and Category
        Task<IEnumerable<BookTableModel>> GetBookByAuthorAsync(int AuthorId);
        Task<IEnumerable<BookTableModel>> GetBookByCategoryAsync(int CategoryId);
        Task<bool> ExistAsync(int BookId);
    }
}

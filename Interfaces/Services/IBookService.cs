using BookStoreWepApp.StoreDataModels;

namespace BookStoreWepApp.Interfaces.Services
{
    public interface IBookService
    {
        //get all books
        Task<IEnumerable<BookResponse>> GetAllBooksAsync();
        //Get a book by Id
        Task<BookResponse> GetBookByIdAsync(int BookId);
        //Add a new book to database
        Task<BookResponse> AddBookAsync(BookRequest CreateBook);
        //Update existing book
        Task<BookResponse> UpdateBooksAsync(int BookId, BookRequest updateBook);
        //Delete Book from the database
        Task<bool> DeleteBookAsync(int BookId);

        //By Author and Category
        Task<IEnumerable<BookResponse>> GetBookByAuthorAsync(int AuthorId);
        Task<IEnumerable<BookResponse>> GetBookByCategoryAsync(int CategoryId);
    }
}

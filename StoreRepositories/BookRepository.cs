using BookStoreWepApp.Interfaces.Repostories;
using BookStoreWepApp.StoreDataModels.EntitiesModels;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PracticeWebApp.DataBase;
using System.Net;

namespace BookStoreWepApp.StoreRepositories
{
    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext _context;
        public BookRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // GetAllAsync
        public async Task<IEnumerable<BookTableModel>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .ToListAsync();
        }

        //Get books by Id
        public async Task<BookTableModel> GetByIdAsync(int BookId)
        {
            return await _context.Books
                .Include(b => b.Author)
               .Include(b => b.Category)
               .FirstOrDefaultAsync(b => b.BookId == BookId );
            
        }

        //Add a new book
        public async Task<BookTableModel>AddAsync(BookTableModel CreateBook)
        {
          await _context.Books.AddAsync(CreateBook);
            await _context.SaveChangesAsync();

            await _context.Entry(CreateBook).Reference(b => b.Author).LoadAsync();
            await _context.Entry(CreateBook).Reference(b => b.Category).LoadAsync();
            return CreateBook;
        }

        //update an existing book
        public async Task UpdateAsync(BookTableModel UpdateBook)
        {
            _context.Books.Update(UpdateBook);
            await _context.SaveChangesAsync();
           
        }
        //Delete a book
        public async Task DeleteAsync(BookTableModel DeleteBook)
        {
            _context.Books.Remove(DeleteBook);
            await _context.SaveChangesAsync();
            
        }
        //Get books by Author ID
        public async Task<IEnumerable<BookTableModel>> GetBookByAuthorAsync(int AuthorId)
        {
            return await _context.Books.Where(b => b.AuthorId == AuthorId).ToListAsync();
        }
        
        //Get books by category
        public async Task<IEnumerable<BookTableModel>> GetBookByCategoryAsync(int CategoryId)
        {
            return await _context.Books
                 .Include(b => b.Author)
                .Include(b => b.Category)
                .ToListAsync();
        }
        //Check if book exist
        public async Task<bool> ExistAsync(int BookId)
        {
            return await _context.Books.AnyAsync(b => b.BookId == BookId);
        }
    }
}

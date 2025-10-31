using BookStoreWepApp.Interfaces.Repostories;
using BookStoreWepApp.StoreDataModels.EntitiesModels;
using Microsoft.EntityFrameworkCore;
using PracticeWebApp.DataBase;

namespace BookStoreWepApp.StoreRepositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly ApplicationDbContext _context;
        public AuthorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //Get all author
        public async Task<IEnumerable<AuthorModel>> GetAllAsync()
        {
            return await _context.Author.ToListAsync();
        }

        //Get author by Id
        public async Task<AuthorModel> AuthorByIdAsync(int AuthorId)
        {
            return await _context.Author.FindAsync(AuthorId);
        }
        //Get books with author Id
        public async Task<AuthorModel> GetAuthorBooksAsync(int AuthorId)
        {
            return await _context.Author
                .Include(a => a.Books)
                .ThenInclude(b => b.Category)
              .FirstOrDefaultAsync(a => a.AuthorId == AuthorId);
        }
         //Add author
         public async Task<AuthorModel> AddAsync(AuthorModel NewAuthor)
        {
            try
            {


                await _context.Author.AddAsync(NewAuthor);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
             
        }
            return NewAuthor;

        }

        //Update existing author
        public async Task UpdateAsync(AuthorModel UpdateAuthor)
        {
            _context.Author.Update(UpdateAuthor);
            await _context.SaveChangesAsync();
           
        }
        //Delete Author
        public async Task DeleteAsync(AuthorModel DeleteAuthor)
        {
            _context.Author.Remove(DeleteAuthor);
            await _context.SaveChangesAsync();

        }
        public async Task<bool> ExistAsync(int AuthorId)
        {
            return await _context.Author.AnyAsync(a  => a.AuthorId == AuthorId);
        }

        public async Task<bool> ExistByNameAsync(string firstName, string lastName)
        {
            return await _context.Author.AnyAsync(a => a.FirstName == firstName && a.LastName == lastName);
        }

    }
}

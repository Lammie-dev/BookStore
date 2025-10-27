using BookStoreWepApp.Interfaces.Repostories;
using BookStoreWepApp.StoreDataModels.EntitiesModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
namespace PracticeWebApp.DataBase

{
    public class ApplicationDbContext  : DbContext
    {
       public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
       
        public DbSet<BookTableModel> Books { get; set; }
        public DbSet<AuthorModel> Author { get; set; }
        public DbSet<CategoryModel> Category { get; set; }
      
       
    }
}

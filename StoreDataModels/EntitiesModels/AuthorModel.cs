using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;
using System.ComponentModel.DataAnnotations;

namespace BookStoreWepApp.StoreDataModels.EntitiesModels
{
    public class AuthorModel
    {
        [Key]
        public int AuthorId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email {  get; set; }
        public string Biography { get; set; }
        public string DateOfBirth { get; set; }
        public string ImageUrl { get; set; }
       
        public ICollection<BookTableModel> Books { get; set; }

    }
}

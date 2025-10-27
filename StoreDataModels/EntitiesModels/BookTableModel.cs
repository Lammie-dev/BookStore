using System.ComponentModel.DataAnnotations;

namespace BookStoreWepApp.StoreDataModels.EntitiesModels
{
    /// <summary>
    /// 
    ///the arrangement of book details in database table
    /// </summary>
    public class BookTableModel
    {

        [Key]
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public CategoryModel Category { get; set; }
        public int AuthorId { get; set; }
        public AuthorModel Author { get; set; }   
        public string ISBN { get; set; }
        public string PublishedYear {  get; set; }
        public string Price { get; set; }
        public string StockQuantity { get; set; } 
        public string ImageUrl { get; set; }
        public DateTime PurchaseDate { get; set; }


      

    }
}

using System.ComponentModel.DataAnnotations;

namespace BookStoreWepApp.StoreDataModels.EntitiesModels
{
    public class CategoryModel
    {
        [Key]
        public int CategoryId { get; set; }
        public string CategoryName {  get; set; }
        public string CategoryDescription { get; set; }

        public ICollection<BookTableModel> Books { get; set; }
        public AuthorModel Author { get; set; }
    }
}

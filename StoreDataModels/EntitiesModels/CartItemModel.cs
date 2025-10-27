namespace BookStoreWepApp.StoreDataModels.EntitiesModels
{
    public class CartItemModel
    {
        public int CartItemId { get; set; }
        public int CartId { get; set; }
        public CartModel Cart { get; set; }
        public int BookId { get; set; }
        public BookTableModel Book { get; set; }
        public string Quantity { get; set; }
        public string UnitPrice { get; set; }
        public string SubTotal { get; set; }

    
    }
}

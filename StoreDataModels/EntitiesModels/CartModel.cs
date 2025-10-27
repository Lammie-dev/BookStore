namespace BookStoreWepApp.StoreDataModels.EntitiesModels
{
    public class CartModel
    {
        public int CartId { get; set; }
        public int UserId { get; set; }
        public UserModel User { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
        public string TotalAmount { get; set; }
        public ICollection<CartItemModel> CartItems { get; set; }
    }
}

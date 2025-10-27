using BookStoreWepApp.StoreDataModels.EntitiesModels;

namespace BookStoreWepApp.StoreDataModels.DataEntries_APIModels.Response
{
    public class CartResponse
    {
      public int CartId { get; set; }
        public CartModel Cart { get; set; }
        public int UserId { get; set; }
        public UserModel User { get; set; }
        public string TotalAmount { get; set; }
        public CartItemResponse CartItem { get; set; }
    }
}

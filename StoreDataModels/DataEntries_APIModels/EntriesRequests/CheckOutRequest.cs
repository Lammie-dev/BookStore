namespace BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests
{
    public class CheckOutRequest
    {
       public int UserId { get; set; }
        public UserModel User { get; set; }
        public ShippingAddress ShippingAddress { get; set; }
        public string PaymentMethod { get; set; }
    }
}

namespace BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests
{
    public class PaymentRequest
    {
        public string Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
    }
}

using BookStoreWepApp.StoreDataModels.EntitiesModels;

namespace BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests
{
    public class ShippingDetailsRequest
    {
        public int ShippingId { get; set; }
        public int OrderId { get; set; }
        public string TrackingNumber { get; set; }
        public ShippingStatus Status { get; set; }
        public DateTime ExpectedDeliveryDate { get; set; }

    }
}

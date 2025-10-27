using BookStoreWepApp.StoreDataModels.DataEntries_APIModels.EntriesRequests;
using BookStoreWepApp.StoreDataModels.EntitiesModels;

namespace BookStoreWepApp.StoreDataModels
{
    public class ShippingDetails
    {
        public int ShippingId { get; set; }
        public int OrderId { get; set; }
        public OrderModel Order { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string TrackingNumber { get; set; }
        public ShippingStatus Status { get; set; }

    }
}

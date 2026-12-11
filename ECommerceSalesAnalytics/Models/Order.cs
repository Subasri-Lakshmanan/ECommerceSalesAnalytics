
namespace ECommerceSalesAnalytics.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string Category { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsDelivered { get; set; }
    }
}

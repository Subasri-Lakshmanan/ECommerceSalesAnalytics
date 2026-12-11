
using ECommerceSalesAnalytics.Models;

namespace ECommerceSalesAnalytics
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };

            Console.WriteLine("========================================");
            Console.WriteLine("       E-COMMERCE SALES ANALYTICS");
            Console.WriteLine("========================================");

            var deliveredOrders = orders
                .Where(o => o.IsDelivered)
                .ToList();

            Console.WriteLine("\n1. DELIVERED ORDERS");

            deliveredOrders.ForEach(o =>
                Console.WriteLine($"Order ID: {o.OrderId} | Customer: {o.CustomerName} | Amount: ₹{o.TotalAmount}"));

            var highValueOrders = orders
                .Where(o => o.TotalAmount > 500)
                .ToList();

            Console.WriteLine("\n2. HIGH VALUE ORDERS (Above ₹500)");

            highValueOrders.ForEach(o =>
                Console.WriteLine($"Order ID: {o.OrderId} | Customer: {o.CustomerName} | Amount: ₹{o.TotalAmount}"));

            var totalSales = orders
                .Sum(o => o.TotalAmount);

            Console.WriteLine("\n3. TOTAL SALES");
            Console.WriteLine($"Total Sales Amount: ₹{totalSales}");

            var highestOrder = orders
                .MaxBy(o => o.TotalAmount);

            Console.WriteLine("\n4. HIGHEST VALUE ORDER");
            Console.WriteLine($"Customer: {highestOrder?.CustomerName}");
            Console.WriteLine($"Order ID: {highestOrder?.OrderId}");
            Console.WriteLine($"Amount: ₹{highestOrder?.TotalAmount}");

            var categorySales = orders
                .GroupBy(o => o.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalOrders = g.Count(),
                    TotalAmount = g.Sum(o => o.TotalAmount)
                })
                .ToList();

            Console.WriteLine("\n5. CATEGORY-WISE SALES");

            categorySales.ForEach(c =>
                Console.WriteLine($"Category: {c.Category} | Orders: {c.TotalOrders} | Sales: ₹{c.TotalAmount}"));

            var pendingCustomers = orders
                .Where(o => !o.IsDelivered)
                .Select(o => o.CustomerName)
                .ToList();

            Console.WriteLine("\n6. CUSTOMERS WITH PENDING ORDERS");

            pendingCustomers.ForEach(name =>
                Console.WriteLine($"Customer: {name}"));

            var averageOrderValue = orders
                .Average(o => o.TotalAmount);

            Console.WriteLine("\n7. AVERAGE ORDER VALUE");
            Console.WriteLine($"Average Order Value: ₹{averageOrderValue:F2}");

            var electronicsOrders = orders
                .Where(o => o.Category == "Electronics")
                .OrderByDescending(o => o.TotalAmount)
                .ToList();

            Console.WriteLine("\n8. ELECTRONICS ORDERS (Highest to Lowest)");

            electronicsOrders.ForEach(o =>
                Console.WriteLine($"Customer: {o.CustomerName} | Amount: ₹{o.TotalAmount}"));

            Console.WriteLine("\n========================================");
            Console.WriteLine("       ANALYTICS COMPLETED");
            Console.WriteLine("========================================");
        }
    }
}

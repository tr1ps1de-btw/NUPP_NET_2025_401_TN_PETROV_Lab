using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Common
{
    public class Order
    {
        public Guid OrderId { get; set; } = Guid.NewGuid();
        public Customer Customer { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "New";
        public string PaymentMethod { get; set; }

        // Делегати та події 
        public delegate void OrderEventHandler(Order sender);
        public static event OrderEventHandler OnOrderCreated;
        public static event OrderEventHandler OnOrderStatusChanged;

        // Конструктор
        public Order(Customer customer, List<Product> products, string paymentMethod, decimal defaultDiscount = 0)
        {
            Customer = customer;
            PaymentMethod = paymentMethod;

            foreach (var product in products)
            {
                Items.Add(new OrderItem { Product = product, DiscountPercent = defaultDiscount });
            }

            OnOrderCreated?.Invoke(this);
        }

        public void ChangeStatus(string newStatus)
        {
            Status = newStatus;
            OnOrderStatusChanged?.Invoke(this);
        }

        public decimal TotalPrice()
        {
            decimal sum = 0;
            foreach (var item in Items)
            {
                sum += item.ItemTotal();
            }
            return sum;
        }

        public class OrderItem
        {
            public Product Product { get; set; }
            public decimal DiscountPercent { get; set; } = 0;

            public decimal ItemTotal() => Product.GetDiscountPrice(DiscountPercent);
        }
    }

}

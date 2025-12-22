using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore.Infrastructure.Models
{
    public class OrderModel
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }

        // Зовнішній ключ для зв'язку з Customer
        public int CustomerId { get; set; }
        public virtual CustomerModel? Customer { get; set; }
    }
}
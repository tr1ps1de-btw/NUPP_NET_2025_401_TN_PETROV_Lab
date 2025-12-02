using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Common
{
    public abstract class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }

        protected Product(string name, decimal price, string description) 
        {
            Name = name;
            Price = price;
            Description = description;
        }

        public abstract string GetInfo();
    }

    public static class ProductExtensions
    {
        // Метод розширення
        public static decimal GetDiscountPrice(this Product product, decimal discountPercent)
        {
            if (discountPercent < 0 || discountPercent > 100)
                throw new ArgumentException("Знижка");

            return product.Price - (product.Price * discountPercent / 100);
        }
    }

}

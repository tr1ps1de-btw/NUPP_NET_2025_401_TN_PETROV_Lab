using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Common
{
    public class Electronics : Product
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int WarrantyMonths { get; set; }

        public Electronics(string name, decimal price, string description, string brand, string model, int warranty)
            : base(name, price, description)
        {
            Brand = brand;
            Model = model;
            WarrantyMonths = warranty;
        }
        // Метод
        public override string GetInfo()
        {
            return $"Electronics: {Brand} {Model}, {Name}, Warranty: {WarrantyMonths} months, Price: {Price} UAH";
        }
    }
}

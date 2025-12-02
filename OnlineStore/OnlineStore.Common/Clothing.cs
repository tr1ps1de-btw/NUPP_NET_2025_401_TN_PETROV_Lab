using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Common
{
    public class Clothing : Product
    {
        public string Size { get; set; }
        public string Color { get; set; }
        public string Material { get; set; }

        public Clothing(string name, decimal price, string description, string size, string color, string material)
            : base(name, price, description)
        {
            Size = size;
            Color = color;
            Material = material;
        }

        public override string GetInfo()
        {
            return $"Clothing: {Name}, Size: {Size}, Color: {Color}, Material: {Material}, Price: {Price} UAH";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Common
{
    public class Customer : User
    {
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public int LoyaltyPoints { get; set; }

        //  Статичне поле 
        public static int TotalCustomers { get; private set; } = 0;

        public Customer(string username, string email, string address, string phone)
            : base(username, email)
        {
            Address = address;
            PhoneNumber = phone;
            LoyaltyPoints = 0;

            TotalCustomers++;
        }

        // Статичний метод 
        public static void ShowTotalCustomers()
        {
            Console.WriteLine($"Загальна кiлькiсть покупцiв: {TotalCustomers}");
        }

        public override string GetRole() => "Customer";
    }

}

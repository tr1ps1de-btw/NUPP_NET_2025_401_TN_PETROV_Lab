using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore.Infrastructure.Models
{
    public abstract class UserModel
    {
        public int Id { get; set; } // Первинний ключ
        public string Username { get; set; }
        public string Email { get; set; }
    }

    public class CustomerModel : UserModel
    {
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        // Зв'язок 1:Багатьох (Один клієнт - багато замовлень)
        public virtual ICollection<OrderModel> Orders { get; set; }
    }

    public class AdminModel : UserModel
    {
        public string Department { get; set; }
        public bool HasFullAccess { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Common
{
    public abstract class User
    {
        public Guid UserId { get; set; } = Guid.NewGuid();
        public string Username { get; set; }
        public string Email { get; set; }
        public DateTime RegisteredAt { get; set; }

        protected User(string username, string email)
        {
            Username = username;
            Email = email;
            RegisteredAt = DateTime.Now;
        }

        public abstract string GetRole();
    }
}

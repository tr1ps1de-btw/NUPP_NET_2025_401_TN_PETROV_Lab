using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Common
{
    public class Admin : User
    {
        public string Department { get; set; }
        public string Position { get; set; }
        public bool HasFullAccess { get; set; }

        public Admin(string username, string email, string department, string position, bool hasFullAccess)
            : base(username, email)
        {
            Department = department;
            Position = position;
            HasFullAccess = hasFullAccess;
        }

        public override string GetRole() => "Admin";
    }
}

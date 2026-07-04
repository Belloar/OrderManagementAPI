using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagementAPI.Entities
{
    public class Admin: BaseEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public ICollection<UserRole> Roles { get; set; }
    }
}

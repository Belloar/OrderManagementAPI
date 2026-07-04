using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagementAPI.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id = Guid.NewGuid();

    }
}

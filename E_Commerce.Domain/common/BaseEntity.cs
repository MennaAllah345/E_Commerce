using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Domain.common
{
    public abstract class BaseEntity <Tkey>
    {
        public Tkey Id { get; set; } = default; 
    }
}

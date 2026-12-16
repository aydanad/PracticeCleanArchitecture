using Clean_arch.Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.OrdersAgg.Exceptions
{
    public class ProductNotFoundEception:BaseDomainException
    {
        public ProductNotFoundEception():base("Product Not Found")
        {
            
        }
    }
}

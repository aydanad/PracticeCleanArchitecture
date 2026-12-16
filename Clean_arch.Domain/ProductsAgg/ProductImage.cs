using Clean_arch.Domain.Shared;
using Clean_arch.Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.ProductsAgg
{
    public class ProductImage:BaseEntity
    {
        public ProductImage(long productId, string imageName)
        {
            NullOrEmptyDominDataEception.CheckString(imageName, "imageName");
 
            ProductId = productId;
            ImageName = imageName;
        }

        public long  ProductId { get;private set; }
        public long Id { get;private set; }
        public string ImageName { get; private set; }
    }
}

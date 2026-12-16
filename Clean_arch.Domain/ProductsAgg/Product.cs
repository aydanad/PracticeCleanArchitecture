using Clean_arch.Domain.ProductsAgg;
using Clean_arch.Domain.Shared;
using Clean_arch.Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.Products
{
    public class Product: BaseAggregate
    {
        public string Description { get; set; }
        public string Title { get; private set; }
        public Money Price { get; private set; }
        public  ICollection<ProductImage> Images { get;private set; }
        public Product(string title, Money price, string description)
        {
            Guard(title);
            Title = title;
            Price = Money.FromToman(price.Value);
            Images = new List<ProductImage>();
            Description = description;
        }

        public void Edit(string title, Money price, string description)
        {
            Guard(title);
            Title = title;
            Price = price;
            Description = description;
        }

        private void Guard(string title)
        {
            NullOrEmptyDominDataEception.CheckString(title, nameof(title));
        }

        public void AddImage(string imageName)
        {

            Images.Add(new ProductImage(Id,imageName));
        }
        public void RemoveImage(long id)
        {
            var images = Images.FirstOrDefault(h => h.Id == id);

            if (images == null)
                throw new Exception("");
            Images.Remove(images);
        }
    }
}

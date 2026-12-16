
using Clean_arch.Domain.Products;
using Clean_arch.Domain.Shared;

namespace Clean_arch.Test.Unit.Builders
{
    internal class ProductBuilder
    {
        public string _title = "test";
        public Money _money = new Money(10000);
        public string _description;


        public ProductBuilder SetTitle(string title)
        {
            _title = title;
            return this;
        }
        public ProductBuilder SetMoney(int money)
        {
            _money = new Money(money);
            return this;
        }
        public ProductBuilder SetDescription(string description)
        {
            _description = description;
            return this;
        }
        public  Product Build()
        {
            return new Product(_title, _money,_description); 
        }
    }
}

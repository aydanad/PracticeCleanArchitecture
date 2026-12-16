using Clean_arch.Domain.Shared;
using Clean_arch.Domain.Shared.Exceptions;
using Clean_arch.Test.Unit.Builders;
using FluentAssertions;
using FluentAssertions.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace Clean_arch.Test.Unit.ProductsAgg
{
    public class ProductTests
    {
        private ProductBuilder _productBuilder;
        public ProductTests()
        {
            _productBuilder = new ProductBuilder();
        }
        [Fact]
        public void Constructor_Should_Create_Product_When_Date_Is_Ok()
        {
            //arange
            _productBuilder.SetTitle("test2").SetMoney(1000).Build();

            //act
            var product = _productBuilder.Build();
            //asserts
            product.Title.Should().Be("test2");
        }
        [Fact]
        public void Constructor_Should_Trow_NullOrEmptey_When_Title_isNull()
        {
            //act
            var action = new Action(() =>
            {
                _productBuilder.SetTitle("").Build();
            });


            //asserts
            action.Should().ThrowExactly<NullOrEmptyDominDataEception>().WithMessage("title is null or emptey");
        }
        [Fact]
        public void Edit_Should_Update_Product_When_Date_Is_Ok()
        {
            //arange
            var product = _productBuilder.SetTitle("test2").SetMoney(1000).Build();

            //act
            product.Edit("edited", new Money(20000),"ffffff");
            //asserts
            product.Title.Should().Be("edited");
            product.Price.Should().Be("20000");

        }
        [Fact]
        public void Edit_Should_Trow_NullOrEmptey_When_Title_isNull()
        {
            //arange
            var product = _productBuilder.SetTitle("test2").SetMoney(1000).Build();

            //act
            var action =  () =>
            {
                product.Edit("", new Money(20000), "");
            };

            //asserts
            action.Should().ThrowExactly<NullOrEmptyDominDataEception>().WithMessage("title is null or emptey");


        }
        [Fact]
        public void SetImage_Should_Add_New_Image_To_Product()
        {
            //arange
            var product = _productBuilder.SetTitle("test2").SetMoney(1000).Build();

            //act
            product.AddImage("test.png");
            //asserts
            product.Images.Should().HaveCount(1);

        }
        [Fact]
        public void SetImage_Should_Remove_Image_When_Image_Is_Exist()
        {
            //arange
            var product = _productBuilder.SetTitle("test2").SetMoney(1000).Build();
            product.AddImage("test.png");
            //act
            product.RemoveImage(0);
            //asserts
            product.Images.Should().HaveCount(1);

        }
        [Fact]
        public void SetImage_Should_Trow_NullOrEmptey_When_Image_Is_Not_Exist()
        {
            //arange
            var product = _productBuilder.SetTitle("test2").SetMoney(1000).Build();

            //act
            var action = () => product.RemoveImage(0);
            //asserts
            action.Should().ThrowExactly<NullOrEmptyDominDataEception>().WithMessage("title is null or emptey");

        }
    }
}

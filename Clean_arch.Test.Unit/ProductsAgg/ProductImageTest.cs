using Clean_arch.Domain.ProductsAgg;
using Clean_arch.Domain.Shared.Exceptions;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Test.Unit.ProductsAgg
{
    public class ProductImageTest
    {
        [Fact]
        public void Should_Create_New_ProductImage_When_Data_Is_Ok()
        {
            //arrange
            var productImage = new ProductImage(1, "test.png");


            //asserts
            productImage.ImageName.Should().Be("test.png");
        }
        [Fact]
        public void Costractor_Should_Throw_NullOrEmptyDominDataEception_When_ImageName_Is_Null()
        {
            //arrange
            var result=()=> new ProductImage(1, "");


            //asserts
            result.Should().ThrowExactly<NullOrEmptyDominDataEception>()
                .WithMessage("imageName is null or empty");
        }
    }
}

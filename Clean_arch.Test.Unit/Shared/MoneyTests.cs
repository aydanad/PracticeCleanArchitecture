using Clean_arch.Domain.ProductsAgg;
using Clean_arch.Domain.Shared;
using Clean_arch.Domain.Shared.Exceptions;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Test.Unit.Shared
{
    public class MoneyTests
    {
        [Fact]
        public void Constractor_Should_Set_Value_When_Value_Bigger_Than_Zero()
        {
            var money = new Money(10000);

            money.Value.Should().Be(10000);
        }
        [Fact]
        public void Constractor_Should_Trow_NullOrEmptyDominDataEception_When_Value_Less_Than_Zero()
        {
            //arrange
            var result = () => new Money(-100);


            //asserts
            result.Should().ThrowExactly<NullOrEmptyDominDataEception>()
                .WithMessage("imageName is null or empty");
        }
        [Fact]
        public void FromRial_Should_Create_New_Money()
        {
            var money =  Money.FromRial(1000);

            money.Value.Should().Be(1000);
        }
        [Fact]
        public void FromToman_Should_Create_New_Money_WithValue()
        {
            var fromValue = 1000;
            var money = Money.FromToman(fromValue);

            money.Value.Should().Be(fromValue*10);
        }
        [Fact]
        public void Plus_Oprator_Should_Sum_Value_And_Return_New_Money()
        {
            var money1 = Money.FromRial(1000);
            var money2 = Money.FromRial(5000);
            var result = money1 + money2;
            result.Value.Should().Be(60000);
        }
        [Fact]
        public void ToString_Should_Return_MoneyValue_To_String_Format()
        {
            var money1 = Money.FromRial(1000);

            var result = money1.ToString();
            result.Should().Be("10,000");
        }
        [Fact]
        public void Minus_Oprator_Should_Subtract_Value_And_Return_New_Money()
        {
            var money1 = Money.FromRial(1000);
            var money2 = Money.FromRial(5000);
            var result = money2 - money1;
            result.Value.Should().Be(40000);
        }
    }
}

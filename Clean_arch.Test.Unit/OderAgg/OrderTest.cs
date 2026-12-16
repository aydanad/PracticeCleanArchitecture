using Clean_arch.Domain.Orders;
using Clean_arch.Domain.OrdersAgg.Events;
using Clean_arch.Domain.OrdersAgg.Services;
using Clean_arch.Domain.Shared.Exceptions;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Test.Unit.OderAgg
{
    public class OrderTest
    {
        [Fact]
        public void Sould_Create_Order()
        {
            var order = new Order(1);
            order.UserId.Should().Be(1);
            order.IsFinally.Should().Be(false);
        }
        [Fact]
        public void Should_Finally_Order_AndDominEvent()
        {
            var order = new Order(1);

            order.Finally();

            order.DomainEvents.Should().ContainEquivalentOf(new OrderFinalized(1, 0));
        }
        [Fact]
        public void AddItem_Should_Trow_Order_ProductNotFoundEception_When_Product_Not_Exist()
        {
            var order = new Order(1);
            var orderDominService = Substitute.For<IOrderDomainService>();
            orderDominService.IsProductNotExist(Arg.Any<long>()).Returns(true);
            order.AddItem(1,2,30000, orderDominService);

            order.DomainEvents.Should().ContainEquivalentOf(new OrderFinalized(1, 0));
        }
        [Fact]
        public void AddItem_Should_Add_new_Item_To_Order()
        {
            var order = new Order(1);
            var orderDominService = Substitute.For<IOrderDomainService>();
            orderDominService.IsProductNotExist(Arg.Any<long>()).Returns(true);
            order.AddItem(1, 2, 30000, orderDominService);

            order.TotalItems.Should().Be(2);
        }
        [Fact]
        public void AddItem_Should_Not_Add_Item_To_Order_When_Product_Exist_In_Order()
        {
            var order = new Order(1);
            var orderDominService = Substitute.For<IOrderDomainService>();
            orderDominService.IsProductNotExist(Arg.Any<long>()).Returns(true);
            order.AddItem(1, 2, 30000, orderDominService);

            order.AddItem(1, 3, 30000, orderDominService);

            order.TotalItems.Should().Be(5);
        }
        [Fact]
        public void RemoveItem_Should_Not_Trow_InvalidDomainDataException_When_Product_Is_Not_Exist_In_Order()
        {
            var order = new Order(1);
            var orderDominService = Substitute.For<IOrderDomainService>();
            orderDominService.IsProductNotExist(Arg.Any<long>()).Returns(true);
            var action = () => order.RemoveItem(1);

            action.Should().ThrowExactly<InvalidDominDataException>();
        }
        [Fact]
        public void Should_Remove_Item_From_Order()
        {
            var order = new Order(1);
            var orderDominService = Substitute.For<IOrderDomainService>();
            orderDominService.IsProductNotExist(Arg.Any<long>()).Returns(true);
            order.AddItem(1, 3, 30000, orderDominService);
            order.RemoveItem(1);

            order.TotalItems.Should().Be(0);
        }
    }
}

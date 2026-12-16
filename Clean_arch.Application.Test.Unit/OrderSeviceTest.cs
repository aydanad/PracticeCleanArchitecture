
using Clean_arch.Contracts;
using Clean_arch.Domain.Orders.Repository;
using FluentAssertions;
using NSubstitute;

namespace Clean_arch.Application.Test.Unit
{
    public class OrderSeviceTest
    {
       private readonly IOrderRepository _repository;
        private readonly ISMSService _smsSerivce;
        public OrderSeviceTest()
        {
            _repository = Substitute.For<IOrderRepository>();
            _smsSerivce = Substitute.For<ISMSService>();
        }
        [Fact]
        public void Should_Add_Order()
        {
            //arrange
            var command = new AddOrderDto(1, 2, 30000);
            //act
            _orderService.AddOrder(command);
            //arrange
            _repository.Received(1).SaveChanges();
        }
        [Fact]
        public void Should_finnally_Order_And_Send_Sms()
        {
            //arrange
            _repository.GetById(Arg.Any<long>()).Returns(new Clean_arch.Domain.Orders.Order(1));
            var command = new FinallyOrderDto(1);
            //act
            _orderService.FinallyOrder(command);
            //arrange
            _repository.Received(1).SaveChanges();
            _repository.Received(1).SendSms(Arg.Any<SMSBody>());
        }
        [Fact]
        public void Should_Return_Order_By_Id()
        {
            //arrange
            _repository.GetById(Arg.Any<long>()).Returns(new Clean_arch.Domain.Orders.Order(1));
            var command = new FinallyOrderDto(1);
            //act
           var result= _orderService.GetOrderById(1);
            //arrange
            result.UserId.Should().Be(2);
        }
        [Fact]
        public void Should_Return_List_Of_Order()
        {
            //arrange
            _repository.GetLists().Returns(
                new List<Clean_arch.Domain.Orders.Order>() 
            { 
                new Clean_arch.Domain.Orders.Order(1),
                new Clean_arch.Domain.Orders.Order(2)
                });
            var command = new FinallyOrderDto(1);
            //act
            var result = _orderService.GetOrders();
            //arrange
            result.Should().HaveCount(2);
        }
    }
}
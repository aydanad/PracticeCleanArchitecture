using Clean_arch.Domain.Orders;
using Clean_arch.Domain.Users;
using Clean_arch.Domain.UsersAgg.Events;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Test.Unit.UsersAgg
{
    public class UserTest
    {
        [Fact]
        public void Sould_Create_User()
        {
                // Arrange
                var email = "test@example.com";

                // Act
                var user = User.RegisterUser(email);

                // Assert
                user.Should().NotBeNull();
                user.Email.Should().Be(email);

                var domainEvent = user.DomainEvents
                    .Should()
                    .ContainSingle()
                    .Which;

                domainEvent.Should().BeOfType<UserRegistered>();

                var registeredEvent = (UserRegistered)domainEvent;

                registeredEvent.Email.Should().Be(email);
                registeredEvent.UserId.Should().Be(user.Id);
        }
    }
}

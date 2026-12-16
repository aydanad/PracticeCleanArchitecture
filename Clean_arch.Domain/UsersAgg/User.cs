using Clean_arch.Domain.Shared;
using Clean_arch.Domain.Users.ValueObjects;
using Clean_arch.Domain.UsersAgg.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.Users
{
    public class User: BaseAggregate
    {
        public User(string name, string family, string email, PhoneNumber phoneNumber)
        {
            Name = name;
            Family = family;
            Email = email;
            PhoneNumber = phoneNumber;
        }
        public string Name { get; private set; }
        public string Family { get; private set; }
        public string Email { get; private set; }
        public PhoneNumber PhoneNumber { get; private set; }

        public static User RegisterUser(string email)
        {
            var user= new User("", "", null,new PhoneNumber(email));
            user.AddDomainEvent(new UserRegistered(user.Id, email));
            return user;
            
        }
    }
}

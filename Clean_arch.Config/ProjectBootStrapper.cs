
using Clean_arch.Contracts;
using Clean_arch.Domain.Orders.Repository;
using Clean_arch_Infrastructure;
using Clean_arch_Infrastructure.Persistend.Memory;
using Clean_arch_Infrastructure.Persistend.Memory.Order;
using Microsoft.Extensions.DependencyInjection;
using Clean_arch.Application.Product.Create;
using Clean_arch.Infrastructure.Persistend.EF;
using Microsoft.EntityFrameworkCore;

namespace Clean_arch.Config
{
    public class ProjectBootStrapper
    {
        public static void Init(IServiceCollection serviceCollection,string conectionstring)
        {
            serviceCollection.AddScoped<ISMSService, SMSServise>();
            serviceCollection.AddScoped<IOrderRepository, OrderRepository>();
            serviceCollection.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly)
            );
            serviceCollection.AddDbContext<AppDbContext>(option =>
            {
                option.UseSqlServer(conectionstring);
            });
            serviceCollection.AddSingleton<Context>();
        }
    }
}

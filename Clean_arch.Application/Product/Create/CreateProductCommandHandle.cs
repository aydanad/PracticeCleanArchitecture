using Clean_arch.Domain.ProductsAgg;
using Clean_arch.Domain.Shared;
using MediatR;

namespace Clean_arch.Application.Product.Create
{
    public class CreateProductCommandHandle : IRequestHandler<CreateProductCommand>
    {
        private readonly IProductRepository _repository;

        public CreateProductCommandHandle(IProductRepository repository)
        {
            _repository = repository;
        }

        public Task Handle(
            CreateProductCommand request,
            CancellationToken cancellationToken)
        {
            var product = new Clean_arch.Domain.Products.Product(
                request.Title,
                Money.FromToman(request.Price),
                request.Description
            );

            _repository.Add(product);
            _repository.Save();

            return Task.CompletedTask;
        }
    }
}
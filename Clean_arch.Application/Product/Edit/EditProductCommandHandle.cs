using Clean_arch.Domain.ProductsAgg;
using Clean_arch.Domain.Shared;
using MediatR;

namespace Clean_arch.Application.Product.Edit
{
    internal class EditProductCommandHandle : IRequestHandler<EditProductCommand>
    {
        private readonly IProductRepository _repository;

        public EditProductCommandHandle(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task Handle(
            EditProductCommand request,
            CancellationToken cancellationToken)
        {
            var product = await _repository.GetById(request.Id);

            product.Edit(
                request.Title,
                Money.FromToman(request.Price),
                request.Description
            );

            _repository.Update(product);

            await _repository.Save();
        }
    }
}
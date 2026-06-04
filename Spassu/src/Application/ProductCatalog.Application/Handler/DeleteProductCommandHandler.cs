using ProductCatalog.Application.Command;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Handler
{
    public class DeleteProductCommandHandler
    {
        private readonly IProductRepository _repository;

        public DeleteProductCommandHandler(
            IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(
            CreateProductCommand command)
        {
            var product = new Product(
                command.Name,
                command.Price);

            await _repository.DeleteAsync(product);

            return product.Id;
        }
    }
}

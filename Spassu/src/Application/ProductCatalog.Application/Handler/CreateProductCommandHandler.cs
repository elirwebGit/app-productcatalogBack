using ProductCatalog.Application.Command;
using ProductCatalog.Application.DTOs;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Handler
{
    public class CreateProductCommandHandler
    {
        private readonly IProductRepository _repository;

        public CreateProductCommandHandler(
            IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductResponse> Handle(
            CreateProductCommand command)
        {
            var response = new ProductResponse();
            var product = new Product(
                command.Name,
                command.Price);

            await _repository.AddAsync(product);
            response.Message = "Produto adicionado com sucesso";
            response.Success = true;
            return response;
        }
    }
}

using ProductCatalog.Application.Command;
using ProductCatalog.Application.DTOs;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Handler
{
    public class UpdateProductCommandHandler
    {
        private readonly IProductRepository _repository;

        public UpdateProductCommandHandler(
            IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductResponse> Handle(Guid productId,
            UpdateProductCommand command)
        {
             var response = new ProductResponse();

            var product = await _repository.GetByIdAsync(productId);

            if (product is null)
            {
                response.Success = false;
                response.Message = "Produto não encontrado";

                return response;
            }
            product.Update(command.Name, command.Price);

            await _repository.UpdateAsync(product);
            response.Success = true;

            response.Message = "Produto atualizado com sucesso";

            return response;
        }
    }
}


using ProductCatalog.Application.DTOs;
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

        public async Task<ProductResponse> Handle(Guid productId)
        {
            var response = new ProductResponse();

            var product = await _repository.GetByIdAsync(productId);

            if (product is null)
            {
                response.Success = false;
                response.Message = "Produto não encontrado";

                return response;
            }

            await _repository.DeleteAsync(product);

            response.Success = true;
            response.Message = "Produto deletado com sucesso";

            return response;
        }

    }
}


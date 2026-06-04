using ProductCatalog.Application.Command;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Handler
{
    public class GetProductByIdQueryHandler
    {
        private readonly IProductRepository _repository;

        public GetProductByIdQueryHandler(
            IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(
           Guid productId)
        {
     
          var product =  await _repository.GetByIdAsync(productId);

            return product!.Id;
        }
    }
}


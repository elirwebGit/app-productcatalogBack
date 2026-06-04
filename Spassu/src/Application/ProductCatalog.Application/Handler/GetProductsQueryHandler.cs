using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.Query;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Handler
{
    public class GetProductsQueryHandler
    {
        private readonly IProductRepository _repository;

        public GetProductsQueryHandler(
            IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductDto>> Handle(
            GetProductsQuery query)
        {
            var products = await _repository.GetAllAsync();

            return products.Select(x => new ProductDto(
                x.Id,
                x.Name,
                x.Price))
            .ToList();
        }
    }
}

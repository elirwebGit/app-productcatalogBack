using ProductCatalog.Application.Command;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public async Task<Guid> Handle(
            CreateProductCommand command)
        {
            var product = new Product(
                command.Name,
                command.Price);

            await _repository.UpdateAsync(product);

            return product.Id;
        }
    }
}


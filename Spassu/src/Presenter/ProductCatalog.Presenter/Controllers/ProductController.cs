using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using ProductCatalog.Application.Command;
using ProductCatalog.Application.Handler;
using ProductCatalog.Application.Query;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ProductCatalog.Presenter.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly CreateProductCommandHandler _createHandler;
        private readonly GetProductsQueryHandler _queryHandler;
        private readonly DeleteProductCommandHandler _deleteHandler;
        private readonly UpdateProductCommandHandler _updateHandler;

        public ProductController(
            CreateProductCommandHandler createHandler,
            GetProductsQueryHandler queryHandler,
            DeleteProductCommandHandler deleteHandler,
            UpdateProductCommandHandler updateHandler)
        {
            _createHandler = createHandler;
            _queryHandler = queryHandler;
            _deleteHandler = deleteHandler;
            _updateHandler = updateHandler;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateProductCommand command)
        {
            var response = await _createHandler.Handle(command);

            return Created(response.Message, response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result =
                await _queryHandler.Handle(
                    new GetProductsQuery());

            return Ok(result);
        }

        [HttpDelete, Route("delete/{productId}")]
        public async Task<IActionResult> DeletedProduct([FromRoute, BindRequired] Guid productId)
        {
            var deleted = await _deleteHandler.Handle(productId);

            if (!deleted.Success)
                return NotFound();

            return Ok(deleted);
        }

        [HttpPut, Route("{productId}")]
        public async Task<IActionResult> UpdateProduct(Guid productId,
                                                        [FromBody] UpdateProductCommand command)
        {
            var updated =
                await _updateHandler
                    .Handle(productId,command);

            if (!updated.Success)
                return NotFound();

            return Ok(updated);
        }
    }
}

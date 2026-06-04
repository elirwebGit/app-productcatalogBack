using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Application.Command;
using ProductCatalog.Application.Handler;
using ProductCatalog.Application.Query;

namespace ProductCatalog.Presenter.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly CreateProductCommandHandler _createHandler;
        private readonly GetProductsQueryHandler _queryHandler;

        public ProductController(
            CreateProductCommandHandler createHandler,
            GetProductsQueryHandler queryHandler)
        {
            _createHandler = createHandler;
            _queryHandler = queryHandler;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateProductCommand command)
        {
            var id = await _createHandler.Handle(command);

            return Created("", id);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result =
                await _queryHandler.Handle(
                    new GetProductsQuery());

            return Ok(result);
        }
    }
}

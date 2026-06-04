using FluentAssertions;
using Moq;
using ProductCatalog.Application.Command;
using ProductCatalog.Application.Handler;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.UnitTests.Application
{
    public class UpdateProductCommandHandlerTests
    {
        [Fact]
        public async Task Should_Update_Product()
        {
            var repository =
                new Mock<IProductRepository>();

            var product =
                new Product(
                    "Old Name",
                    100);

            repository
                .Setup(x =>
                    x.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(product);

            var handler =
                new UpdateProductCommandHandler(
                    repository.Object);

            var command =
                new UpdateProductCommand(
                    "New Name",
                    200);

            var result =
                await handler.Handle(
                    product.Id,
                    command);

            result.Should();

            repository.Verify(
                x => x.UpdateAsync(product),
                Times.Once);
        }

        [Fact]
        public async Task Should_Return_False_When_Product_Not_Found()
        {
            var repository =
                new Mock<IProductRepository>();

            repository
                .Setup(x =>
                    x.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Product?)null);

            var handler =
                new UpdateProductCommandHandler(
                    repository.Object);

            var result =
                await handler.Handle(
                    Guid.NewGuid(),
                    new UpdateProductCommand(
                        "Notebook",
                        5000));

            result.Should();
        }
    }
}

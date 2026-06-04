using FluentAssertions;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.UnitTests.Domain
{
    public class ProductTests
    {
        [Fact]
        public void Should_Create_Product()
        {
            var product = new Product(
                "Notebook",
                5000);

            product.Name.Should().Be("Notebook");

            product.Price.Should().Be(5000);
        }
    }
}
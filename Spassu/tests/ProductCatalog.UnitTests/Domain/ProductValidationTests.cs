using FluentAssertions;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Exceptions;

namespace ProductCatalog.UnitTests.Domain
{
    public class ProductValidationTests
    {
        [Fact]
        public void Should_Throw_When_Name_Is_Empty()
        {
            Action action =
                () => new Product("", 100);

            action.Should()
                .Throw<DomainException>();
        }

        [Fact]
        public void Should_Throw_When_Price_Is_Invalid()
        {
            Action action =
                () => new Product("Mouse", 0);

            action.Should()
                .Throw<DomainException>();
        }
    }
}

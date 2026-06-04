namespace ProductCatalog.Application.Command
{
    public record CreateProductCommand(
     string Name,
     decimal Price
 );
}
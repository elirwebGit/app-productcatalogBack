namespace ProductCatalog.Application.Command
{
    public record UpdateProductCommand(
     string Name,
     decimal Price
 );
}

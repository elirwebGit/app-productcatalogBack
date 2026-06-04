using ProductCatalog.Domain.Exceptions;

namespace ProductCatalog.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public decimal Price { get; private set; }

        protected Product()
        {
        }

        public Product(string name, decimal price)
        {
            Validate(name, price);

            Id = Guid.NewGuid();
            Name = name;
            Price = price;
        }

        public void Update(string name, decimal price)
        {
            Validate(name, price);

            Name = name;
            Price = price;
        }

        private void Validate(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Nome do Produto é obrigatório");

            if (price <= 0)
                throw new DomainException("Preço deve ser maior do que zero");
        }
    }
}

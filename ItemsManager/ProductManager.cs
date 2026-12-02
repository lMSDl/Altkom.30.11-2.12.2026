using Models;

namespace ItemsManager
{
    internal class ProductManager : EntityManager<Product>
    {
        public ProductManager(string? filePath) : base(filePath)
        {
        }

        protected override void ExtraCreate(Product entity)
        {
            entity.Price = ReadFloat("Price");
            entity.CreatedAt = ReadDate("Created at");
        }

        protected override void ExtraEdit(Product current, Product edited)
        {
            edited.Price = ReadFloat($"Price ({current.Price})", current.Price);
            edited.CreatedAt = ReadDate($"Created at ({current.CreatedAt})", current.CreatedAt);
        }

        public override void Run()
        {
            _service.Create(new Product { Name = "Product 1", Price = 10.99f });

            Product product = new Product();
            product.Name = "Product 2";
            product.Price = 20.99f;
            _service.Create(product);


            base.Run();

            Console.WriteLine("Finished running ProductManager.");
        }

        protected override string GetHeader()
        {
            return base.GetHeader() + " - Price - Created At";
        }
    }
}

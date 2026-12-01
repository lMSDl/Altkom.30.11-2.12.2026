using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ItemsManager
{
    internal class ProductManager : EntityManager
    {
        protected override Entity CreateEntity()
        {
            return new Product();
        }

        protected override void ExtraCreate(Entity entity)
        {
            Product product = (Product)entity;

            product.Price = ReadFloat("Price");
            product.CreatedAt = ReadDate("Created at");
        }

        protected override void ExtraEdit(Entity current, Entity edited)
        {
            Product currentProduct = (Product)current;
            Product editedProduct = (Product)edited;

            editedProduct.Price = ReadFloat($"Price ({currentProduct.Price})", currentProduct.Price);
            editedProduct.CreatedAt = ReadDate($"Created at ({currentProduct.CreatedAt})", currentProduct.CreatedAt);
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

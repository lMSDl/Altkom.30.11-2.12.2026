
using Models;
using Services.InMemory;
using Services.Interfaces;

IProductsService service = new ProductsService();

service.Create(new Product { Name = "Product 1", Price = 10.99f });

Product product = new Product();
product.Name = "Product 2";
product.Price = 20.99f;
service.Create(product);



foreach (var item in service.ReadAll())
{
    Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Price: {item.Price}, CreatedAt: {item.CreatedAt}");
}

service.Delete(1);

Console.WriteLine("---");

foreach (var item in service.ReadAll())
{
    Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Price: {item.Price}, CreatedAt: {item.CreatedAt}");
}

service.Create(new Product { Name = "Product 3", Price = 30.99f });
service.Update(2, new Product { Name = "Updated Product 2", Price = 25.99f });

Console.WriteLine("---");

foreach (var item in service.ReadAll())
{
    Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Price: {item.Price}, CreatedAt: {item.CreatedAt}");
}

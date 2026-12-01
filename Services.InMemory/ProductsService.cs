using Models;
using Services.Interfaces;

namespace Services.InMemory
{
    // : IProductsService - oznacza, że klasa ProductsService implementuje interfejs IProductsService.
    // W praktyce oznacza to, że klasa ProductsService musi dostarczyć implementację wszystkich metod zadeklarowanych w interfejsie IProductsService.
    public class ProductsService : IProductsService
    {
        //private IEnumerable<Product> _entities; //interfejs zbyt ograniczony na nasze potrzeby, ponieważ nie pozwala na dodawanie ani usuwanie elementów z kolekcji.
        private ICollection<Product> _entities; //interfejs rozszeżający możliwości IEnumerable o metody dodawania i usuwania elementów z kolekcji.

        public ProductsService()
        {    //inicjalizacja kolekcji, która pozwala na przechowywanie obiektów typu Product.
             //List<Product> jest implementacją interfejsu IEnumerable<Product>, który umożliwia iterowanie po kolekcji produktów.
             //Dzięki temu możemy dodawać, usuwać i modyfikować produkty w tej kolekcji.
            //_entities = new List<Product>();

            //skrócona wersja inicjalizacji pustej kolekcji, która jest zgodna z typem IEnumerable<Product>.
            //zapis wprowadzony w .NET8 (C#12)
            _entities = [];
        }


        public void Create(Product entity)
        {
            int maxId = 0;
            foreach (var product in _entities)
            {
                if (product.Id > maxId)
                {
                    maxId = product.Id;
                }
            }

            entity.Id = maxId + 1;
            _entities.Add(entity);
        }

        public bool Delete(int id)
        {
            Product? entity = Read(id);
            //if (entity == null)
            if (entity is null)
            {
                return false;
            }

            _entities.Remove(entity);
            return true;
        }

        public Product? Read(int id)
        {
            /*Product? entity = null;
            foreach (var product in _entities)
            {
                if (product.Id == id)
                {
                    entity = product;
                    break;
                }
            }
            return entity;*/

            foreach (var product in _entities)
            {
                if (product.Id == id)
                {
                    return product;
                }
            }
            return null;
        }

        public IEnumerable<Product> ReadAll()
        {
            //robimy kopię kolekcji produktów, aby zwrócić ją jako wynik metody.
            //Dzięki temu, jeśli ktoś zmieni kolekcję zwróconą przez metodę ReadAll(), nie wpłynie to na oryginalną kolekcję _entities.

            //return new List<Product>(_entities);
            return [.. _entities]; //zapis wprowadzony w .NET8 (C#12) - tworzy nową kolekcję, która zawiera wszystkie elementy z _entities.
        }

        public bool Update(int id, Product entity)
        {
            /*Product? product = Read(id);
            if(product is null)
                return false;
            _entities.Remove(product);*/
            if(!Delete(id))
            {
                return false;
            }

            entity.Id = id; //przypisujemy id z istniejącego produktu do nowego produktu, aby zachować spójność danych.
            _entities.Add(entity);
            return true;
        }
    }
}

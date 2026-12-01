using Models;
using Services.Interfaces;

namespace Services.InMemory
{
    public class EntitiesService<T> : IEntitiesService<T> where T : Entity
    {
        private ICollection<T> _entities;

        public EntitiesService()
        {
            _entities = [];
        }

        public void Create(T entity)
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
            T? entity = Read(id);
            if (entity is null)
            {
                return false;
            }

            _entities.Remove(entity);
            return true;
        }

        public T? Read(int id)
        {
            foreach (var product in _entities)
            {
                if (product.Id == id)
                {
                    return product;
                }
            }
            return null;
        }

        public IEnumerable<T> ReadAll()
        {
            return [.. _entities];
        }

        public bool Update(int id, T entity)
        {
            if (!Delete(id))
            {
                return false;
            }

            entity.Id = id;
            _entities.Add(entity);
            return true;
        }
    }
}

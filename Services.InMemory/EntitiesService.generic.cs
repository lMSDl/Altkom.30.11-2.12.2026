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
            //DefaultIfEmpty - jeśli kolekcja jest pusta, to zwróć kolekcję z jednym elementem o wartości 0, a następnie weź maksymalną wartość i dodaj 1, aby uzyskać nowy unikalny identyfikator.
            entity.Id = _entities.Select(x => x.Id).DefaultIfEmpty().Max() + 1;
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
            return _entities.SingleOrDefault(x => x.Id == id);
        }

        public IEnumerable<T> ReadAll()
        {
            return _entities.ToList();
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

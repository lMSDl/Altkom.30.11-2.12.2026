using Models;

namespace Services.Interfaces
{
    public interface IEntitiesService<T> where T : Entity
    {
        void Create(T entity);
        T? Read(int id);
        IEnumerable<T> ReadAll();
        bool Update(int id, T entity);
        bool Delete(int id);
    }
}

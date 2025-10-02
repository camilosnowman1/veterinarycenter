using System.Collections.Generic;
using System.Linq;

namespace PetsCenter.Interface
{
    public interface IRepository<T> where T : IEntity
    {
        IQueryable<T> Query { get; }

        IEnumerable<T> GetAll();
        T? GetById(int id);
        void Add(T entity);
        bool Remove(int id);
        void Update(T entity);
    }
}

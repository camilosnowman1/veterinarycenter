using System.Collections.Generic;
using System.Linq;
using PetsCenter.Interface;

namespace PetsCenter.Services
{
    public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly List<T> _items = new();

        public IQueryable<T> Query => _items.AsQueryable();

        public IEnumerable<T> GetAll() => _items;

        public T? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);

        public void Add(T entity)
        {
            if (_items.Any(x => x.Id == entity.Id))
                throw new InvalidOperationException($"Entity with Id {entity.Id} already exists.");
            _items.Add(entity);
        }

        public bool Remove(int id)
        {
            var entity = GetById(id);
            if (entity == null) return false;
            _items.Remove(entity);
            return true;
        }

        public void Update(T entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                _items.Remove(existing);
                _items.Add(entity);
            }
        }
    }
}

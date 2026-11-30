using BookClub.DataAccess.Interfaces;
using BookClub.BusinessEntity.Entities;

namespace BookClub.DataAccess.Repositories
{
    public class InMemoryRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly Dictionary<string, T> _entities = new Dictionary<string, T>();

        public void Add(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            if(!_entities.TryAdd(entity.Id, entity))
            {
                throw new InvalidOperationException($"An entity with ID '{entity.Id}' already exists.");
            }
        }

        public T? GetById(string id)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            return _entities.TryGetValue(id, out T? entity) ? entity : null;
        }

        public IReadOnlyCollection<T> GetAll()
        {
            return _entities.Values.ToList().AsReadOnly();
        }

        public bool Exists(string id)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);

            return _entities.ContainsKey(id);
        }
    }
}

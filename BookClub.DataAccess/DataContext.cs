using BookClub.BusinessEntity.Entities;
using BookClub.DataAccess.Interfaces;
using BookClub.DataAccess.Repositories;

namespace BookClub.DataAccess
{
    public class DataContext
    {
        public IRepository<Book> Books { get; } = new InMemoryRepository<Book>();

        public IRepository<Category> Categories { get; } = new InMemoryRepository<Category>();

        public IRepository<Club> Clubs { get; } = new InMemoryRepository<Club>();

        public IRepository<Event> Events { get; } = new InMemoryRepository<Event>();

        public IRepository<Member> Members { get; } = new InMemoryRepository<Member>();

        public IRepository<Registration> Registrations { get; } = new InMemoryRepository<Registration>();

        public IRepository<Review> Reviews { get; } = new InMemoryRepository<Review>();
    }
}

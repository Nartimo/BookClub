using BookClub.BusinessEntity.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace BookClub.DataAccess.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        void Add(T entity);

        T? GetById(string id);

        IReadOnlyCollection<T> GetAll();

        bool Exists(string id);
    }
}

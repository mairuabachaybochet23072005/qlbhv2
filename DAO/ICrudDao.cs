using System;
using System.Collections.Generic;

namespace WindowsFormsApp1.DAO
{
    public interface ICrudDao<T>
    {
        IEnumerable<T> GetAll();
        T Get(Guid id);
        void Add(T entity);
        void Update(T entity);
        void Delete(Guid id);
    }
}

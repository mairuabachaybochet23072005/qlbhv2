using System;
using System.Collections.Generic;
using System.Linq;

namespace WindowsFormsApp1.DAO.InMemory
{
    public abstract class BaseInMemoryDao<T> where T : class
    {
        protected readonly List<T> List;
        protected BaseInMemoryDao(List<T> list)
        {
            List = list;
        }
        public IEnumerable<T> GetAll() => List.ToList();
        public void Add(T entity) => List.Add(entity);
        public void Update(Func<T, bool> predicate, T entity)
        {
            var idx = List.FindIndex(x => predicate(x));
            if (idx >= 0) List[idx] = entity;
        }
        public void Delete(Func<T, bool> predicate)
        {
            List.RemoveAll(x => predicate(x));
        }
    }
}

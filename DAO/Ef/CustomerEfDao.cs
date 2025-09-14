using System;
using System.Collections.Generic;
using System.Linq;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Data.Ef;

namespace WindowsFormsApp1.DAO.Ef
{
    internal class CustomerEfDao : EfBaseDao<Customer>, ICustomerDao
    {
        public CustomerEfDao(SalesDbContext ctx) : base(ctx) { }
        public void Add(Customer entity)
        {
            if (entity.Id == Guid.Empty) entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.Now;
            AddInternal(entity); Save();
        }
        public void Delete(Guid id)
        {
            var e = Get(id); if (e == null) return; DeleteInternal(e); Save();
        }
        public Customer Get(Guid id) => GetInternal(id);
        public IEnumerable<Customer> GetAll() => Ctx.Customers.AsNoTracking().OrderByDescending(c => c.CreatedAt).ToList();
        public void Update(Customer entity)
        {
            Ctx.Entry(entity).State = System.Data.Entity.EntityState.Modified; Save();
        }
    }
}

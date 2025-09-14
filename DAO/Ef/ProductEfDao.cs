using System;
using System.Collections.Generic;
using System.Linq;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Data.Ef;

namespace WindowsFormsApp1.DAO.Ef
{
    internal class ProductEfDao : EfBaseDao<Product>, IProductDao
    {
        public ProductEfDao(SalesDbContext ctx) : base(ctx) { }
        public void Add(Product entity)
        {
            if (entity.Id == Guid.Empty) entity.Id = Guid.NewGuid();
            AddInternal(entity); Save();
        }
        public void Delete(Guid id)
        {
            var e = Get(id); if (e == null) return; DeleteInternal(e); Save();
        }
        public Product Get(Guid id) => GetInternal(id);
        public IEnumerable<Product> GetAll() => Ctx.Products.AsNoTracking().OrderBy(p => p.Name).ToList();
        public void Update(Product entity)
        {
            Ctx.Entry(entity).State = System.Data.Entity.EntityState.Modified; Save();
        }
    }
}

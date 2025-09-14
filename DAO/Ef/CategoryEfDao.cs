using System;
using System.Collections.Generic;
using System.Linq;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Data.Ef;

namespace WindowsFormsApp1.DAO.Ef
{
    internal class CategoryEfDao : EfBaseDao<Category>, ICategoryDao
    {
        public CategoryEfDao(SalesDbContext ctx) : base(ctx) { }
        public void Add(Category entity)
        {
            if (entity.Id == Guid.Empty) entity.Id = Guid.NewGuid();
            AddInternal(entity); Save();
        }
        public void Delete(Guid id)
        {
            var e = Get(id); if (e == null) return; DeleteInternal(e); Save();
        }
        public Category Get(Guid id) => GetInternal(id);
        public IEnumerable<Category> GetAll() => Ctx.Categories.AsNoTracking().OrderBy(c => c.Name).ToList();
        public void Update(Category entity)
        {
            Ctx.Entry(entity).State = System.Data.Entity.EntityState.Modified; Save();
        }
    }
}

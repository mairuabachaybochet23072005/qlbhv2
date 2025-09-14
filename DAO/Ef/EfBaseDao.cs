using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WindowsFormsApp1.Data.Ef;

namespace WindowsFormsApp1.DAO.Ef
{
    internal abstract class EfBaseDao<TEntity>
        where TEntity : class
    {
        protected readonly SalesDbContext Ctx;
        protected readonly DbSet<TEntity> Set;
        protected EfBaseDao(SalesDbContext ctx)
        {
            Ctx = ctx;
            Set = ctx.Set<TEntity>();
        }
        protected IEnumerable<TEntity> GetAllInternal() => Set.AsNoTracking().ToList();
        protected TEntity GetInternal(Guid id) => Set.Find(id);
        protected void AddInternal(TEntity e) { Set.Add(e); }
        protected void DeleteInternal(object e) { Set.Remove((TEntity)e); }
        protected void Save() { Ctx.SaveChanges(); }
    }
}

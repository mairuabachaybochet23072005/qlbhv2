using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Data.Ef;

namespace WindowsFormsApp1.DAO.Ef
{
    internal class OrderEfDao : EfBaseDao<Order>, IOrderDao
    {
        public OrderEfDao(SalesDbContext ctx) : base(ctx) { }
        public void Add(Order entity)
        {
            if (entity.Id == Guid.Empty) entity.Id = Guid.NewGuid();
            foreach (var l in entity.Lines) { if (l.Id == Guid.Empty) l.Id = Guid.NewGuid(); l.OrderId = entity.Id; }
            Ctx.Orders.Add(entity); Save();
        }
        public void Delete(Guid id)
        {
            var e = Ctx.Orders.Include(o => o.Lines).FirstOrDefault(o => o.Id == id); if (e == null) return; Ctx.OrderLines.RemoveRange(e.Lines); Ctx.Orders.Remove(e); Save();
        }
        public Order Get(Guid id) => Ctx.Orders.Include(o => o.Lines).FirstOrDefault(o => o.Id == id);
        public IEnumerable<Order> GetAll() => Ctx.Orders.AsNoTracking().Include(o => o.Lines).OrderByDescending(o => o.OrderDate).ToList();
        public void Update(Order entity)
        {
            var existing = Ctx.Orders.Include(o => o.Lines).FirstOrDefault(o => o.Id == entity.Id);
            if (existing == null) return;
            Ctx.Entry(existing).CurrentValues.SetValues(entity);
            // Sync lines: remove missing, update existing, add new
            var incomingIds = entity.Lines.Select(l => l.Id).ToHashSet();
            foreach (var l in existing.Lines.ToList()) if (!incomingIds.Contains(l.Id)) Ctx.OrderLines.Remove(l);
            foreach (var l in entity.Lines)
            {
                var found = existing.Lines.FirstOrDefault(x => x.Id == l.Id);
                if (found == null) { if (l.Id == Guid.Empty) l.Id = Guid.NewGuid(); l.OrderId = existing.Id; existing.Lines.Add(l); }
                else Ctx.Entry(found).CurrentValues.SetValues(l);
            }
            Save();
        }
    }
}

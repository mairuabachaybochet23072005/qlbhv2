using System;
using System.Linq;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.DAO.InMemory
{
    public class OrderDao : BaseInMemoryDao<Order>, IOrderDao
    {
        public OrderDao(DataContext ctx) : base(ctx.Orders) { }
        public Order Get(Guid id) => List.FirstOrDefault(p => p.Id == id);
        public void Update(Order entity) => base.Update(p => p.Id == entity.Id, entity);
        public void Delete(Guid id) => base.Delete(p => p.Id == id);
    }
}

using System;
using System.Linq;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.DAO.InMemory
{
    public class CustomerDao : BaseInMemoryDao<Customer>, ICustomerDao
    {
        public CustomerDao(DataContext ctx) : base(ctx.Customers) { }
        public Customer Get(Guid id) => List.FirstOrDefault(p => p.Id == id);
        public void Update(Customer entity) => base.Update(p => p.Id == entity.Id, entity);
        public void Delete(Guid id) => base.Delete(p => p.Id == id);
    }
}

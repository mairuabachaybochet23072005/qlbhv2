using System;
using System.Linq;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.DAO.InMemory
{
    public class ProductDao : BaseInMemoryDao<Product>, IProductDao
    {
        public ProductDao(DataContext ctx) : base(ctx.Products) { }
        public Product Get(Guid id) => List.FirstOrDefault(p => p.Id == id);
        public void Update(Product entity) => base.Update(p => p.Id == entity.Id, entity);
        public void Delete(Guid id) => base.Delete(p => p.Id == id);
    }
}

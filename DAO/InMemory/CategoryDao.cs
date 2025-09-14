using System;
using System.Linq;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.DAO.InMemory
{
    public class CategoryDao : BaseInMemoryDao<Category>, ICategoryDao
    {
        public CategoryDao(DataContext ctx) : base(ctx.Categories) { }
        public Category Get(Guid id) => List.FirstOrDefault(p => p.Id == id);
        public void Update(Category entity) => base.Update(p => p.Id == entity.Id, entity);
        public void Delete(Guid id) => base.Delete(p => p.Id == id);
    }
}

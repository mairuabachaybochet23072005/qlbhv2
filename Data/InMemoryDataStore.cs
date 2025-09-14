using System;
using System.Collections.Generic;
using System.Linq;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Data
{
    public class InMemoryDataStore
    {
        public List<Product> Products { get; } = new List<Product>();
        public List<Customer> Customers { get; } = new List<Customer>();
        public List<Category> Categories { get; } = new List<Category>();
        public List<Order> Orders { get; } = new List<Order>();

        public InMemoryDataStore()
        {
            Seed();
        }

        private void Seed()
        {
            var cat1 = new Category { Code = "CAT01", Name = "Đồ uống" };
            var cat2 = new Category { Code = "CAT02", Name = "Bánh" };
            Categories.AddRange(new[] { cat1, cat2 });

            Products.AddRange(new[]
            {
                new Product { Code = "P001", Name = "Coca Cola", Price = 10000, Stock = 120 },
                new Product { Code = "P002", Name = "Pepsi", Price = 9500, Stock = 80 },
                new Product { Code = "P003", Name = "Bánh Mì", Price = 5000, Stock = 200 }
            });

            Customers.AddRange(new[]
            {
                new Customer { Code = "C001", Name = "Nguyễn Văn A", Phone = "0900000001", Address = "Hà Nội" },
                new Customer { Code = "C002", Name = "Trần Thị B", Phone = "0900000002", Address = "Đà Nẵng" }
            });
        }

        // Generic CRUD helpers
        public void AddProduct(Product p) => Products.Add(p);
        public void UpdateProduct(Product p)
        {
            var idx = Products.FindIndex(x => x.Id == p.Id);
            if (idx >= 0) Products[idx] = p;
        }
        public void DeleteProduct(Guid id) => Products.RemoveAll(p => p.Id == id);

        public void AddCustomer(Customer c) => Customers.Add(c);
        public void UpdateCustomer(Customer c)
        {
            var idx = Customers.FindIndex(x => x.Id == c.Id);
            if (idx >= 0) Customers[idx] = c;
        }
        public void DeleteCustomer(Guid id) => Customers.RemoveAll(c => c.Id == id);

        public void AddCategory(Category c) => Categories.Add(c);
        public void UpdateCategory(Category c)
        {
            var idx = Categories.FindIndex(x => x.Id == c.Id);
            if (idx >= 0) Categories[idx] = c;
        }
        public void DeleteCategory(Guid id) => Categories.RemoveAll(c => c.Id == id);

        public void AddOrder(Order o) => Orders.Add(o);
        public void DeleteOrder(Guid id) => Orders.RemoveAll(o => o.Id == id);
    }
}

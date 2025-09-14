using System.Collections.Generic;
using WindowsFormsApp1.Models;
using System;

namespace WindowsFormsApp1.DAO.InMemory
{
    public class DataContext
    {
        public List<Product> Products { get; } = new List<Product>();
        public List<Customer> Customers { get; } = new List<Customer>();
        public List<Category> Categories { get; } = new List<Category>();
        public List<Order> Orders { get; } = new List<Order>();

        public DataContext()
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
    }
}

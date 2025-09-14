using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.DAO.SqlServer
{
    public class ProductSqlDao : IProductDao
    {
        public void Add(Product entity)
        {
            using (var conn = SqlConnectionFactory.Create())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Products (Id, Code, Name, CategoryId, Price, Stock, Active, CreatedAt) VALUES (@Id,@Code,@Name,@CategoryId,@Price,@Stock,@Active,@CreatedAt)";
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@Code", entity.Code ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Name", entity.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CategoryId", (object)entity.CategoryId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", entity.Price);
                cmd.Parameters.AddWithValue("@Stock", entity.Stock);
                cmd.Parameters.AddWithValue("@Active", entity.Active);
                cmd.Parameters.AddWithValue("@CreatedAt", entity.CreatedAt);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(Guid id)
        {
            using (var conn = SqlConnectionFactory.Create())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Products WHERE Id=@Id";
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Product Get(Guid id)
        {
            using (var conn = SqlConnectionFactory.Create())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id,Code,Name,CategoryId,Price,Stock,Active,CreatedAt FROM Products WHERE Id=@Id";
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read()) return Map(r);
                    return null;
                }
            }
        }

        public IEnumerable<Product> GetAll()
        {
            var list = new List<Product>();
            using (var conn = SqlConnectionFactory.Create())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id,Code,Name,CategoryId,Price,Stock,Active,CreatedAt FROM Products ORDER BY CreatedAt DESC";
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(Map(r));
                }
            }
            return list;
        }

        public void Update(Product entity)
        {
            using (var conn = SqlConnectionFactory.Create())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Products SET Code=@Code, Name=@Name, CategoryId=@CategoryId, Price=@Price, Stock=@Stock, Active=@Active WHERE Id=@Id";
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@Code", entity.Code ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Name", entity.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CategoryId", (object)entity.CategoryId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", entity.Price);
                cmd.Parameters.AddWithValue("@Stock", entity.Stock);
                cmd.Parameters.AddWithValue("@Active", entity.Active);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private Product Map(IDataRecord r)
        {
            return new Product
            {
                Id = r.GetGuid(0),
                Code = r.IsDBNull(1) ? null : r.GetString(1),
                Name = r.IsDBNull(2) ? null : r.GetString(2),
                CategoryId = r.IsDBNull(3) ? (Guid?)null : r.GetGuid(3),
                Price = r.GetDecimal(4),
                Stock = r.GetInt32(5),
                Active = r.GetBoolean(6),
                CreatedAt = r.GetDateTime(7)
            };
        }
    }
}

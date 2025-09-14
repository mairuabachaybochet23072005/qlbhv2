using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WindowsFormsApp1.Models;
namespace WindowsFormsApp1.DAO.SqlServer
{
    public class CustomerSqlDao : ICustomerDao
    {
        public void Add(Customer e) { using (var conn = SqlConnectionFactory.Create()) using (var cmd = conn.CreateCommand()) { cmd.CommandText = "INSERT INTO Customers (Id,Code,Name,Phone,Address,Active,CreatedAt) VALUES (@Id,@Code,@Name,@Phone,@Address,@Active,@CreatedAt)"; cmd.Parameters.AddWithValue("@Id", e.Id); cmd.Parameters.AddWithValue("@Code", (object)e.Code ?? DBNull.Value); cmd.Parameters.AddWithValue("@Name", (object)e.Name ?? DBNull.Value); cmd.Parameters.AddWithValue("@Phone", (object)e.Phone ?? DBNull.Value); cmd.Parameters.AddWithValue("@Address", (object)e.Address ?? DBNull.Value); cmd.Parameters.AddWithValue("@Active", e.Active); cmd.Parameters.AddWithValue("@CreatedAt", e.CreatedAt); conn.Open(); cmd.ExecuteNonQuery(); } }
        public void Delete(Guid id) { using (var conn = SqlConnectionFactory.Create()) using (var cmd = conn.CreateCommand()) { cmd.CommandText = "DELETE FROM Customers WHERE Id=@Id"; cmd.Parameters.AddWithValue("@Id", id); conn.Open(); cmd.ExecuteNonQuery(); } }
        public Customer Get(Guid id) { using (var conn = SqlConnectionFactory.Create()) using (var cmd = conn.CreateCommand()) { cmd.CommandText = "SELECT Id,Code,Name,Phone,Address,Active,CreatedAt FROM Customers WHERE Id=@Id"; cmd.Parameters.AddWithValue("@Id", id); conn.Open(); using (var r = cmd.ExecuteReader()) { if (r.Read()) return Map(r); return null; } } }
        public IEnumerable<Customer> GetAll() { var list = new List<Customer>(); using (var conn = SqlConnectionFactory.Create()) using (var cmd = conn.CreateCommand()) { cmd.CommandText = "SELECT Id,Code,Name,Phone,Address,Active,CreatedAt FROM Customers ORDER BY CreatedAt DESC"; conn.Open(); using (var r = cmd.ExecuteReader()) { while (r.Read()) list.Add(Map(r)); } } return list; }
        public void Update(Customer e) { using (var conn = SqlConnectionFactory.Create()) using (var cmd = conn.CreateCommand()) { cmd.CommandText = "UPDATE Customers SET Code=@Code,Name=@Name,Phone=@Phone,Address=@Address,Active=@Active WHERE Id=@Id"; cmd.Parameters.AddWithValue("@Id", e.Id); cmd.Parameters.AddWithValue("@Code", (object)e.Code ?? DBNull.Value); cmd.Parameters.AddWithValue("@Name", (object)e.Name ?? DBNull.Value); cmd.Parameters.AddWithValue("@Phone", (object)e.Phone ?? DBNull.Value); cmd.Parameters.AddWithValue("@Address", (object)e.Address ?? DBNull.Value); cmd.Parameters.AddWithValue("@Active", e.Active); conn.Open(); cmd.ExecuteNonQuery(); } }
        private Customer Map(IDataRecord r) => new Customer { Id = r.GetGuid(0), Code = r.IsDBNull(1) ? null : r.GetString(1), Name = r.IsDBNull(2) ? null : r.GetString(2), Phone = r.IsDBNull(3) ? null : r.GetString(3), Address = r.IsDBNull(4) ? null : r.GetString(4), Active = r.GetBoolean(5), CreatedAt = r.GetDateTime(6) };
    }
}

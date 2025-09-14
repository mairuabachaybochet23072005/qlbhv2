using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using WindowsFormsApp1.Models;
namespace WindowsFormsApp1.DAO.SqlServer
{
    public class OrderSqlDao : IOrderDao
    {
        public void Add(Order o) { using (var conn = SqlConnectionFactory.Create()) { conn.Open(); using (var tx = conn.BeginTransaction()) { InsertOrder(conn, tx, o); tx.Commit(); } } }
        private void InsertOrder(SqlConnection conn, SqlTransaction tx, Order o)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx; cmd.CommandText = "INSERT INTO Orders (Id,Code,CustomerId,OrderDate) VALUES (@Id,@Code,@CustomerId,@OrderDate)";
                cmd.Parameters.AddWithValue("@Id", o.Id);
                cmd.Parameters.AddWithValue("@Code", (object)o.Code ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CustomerId", o.CustomerId);
                cmd.Parameters.AddWithValue("@OrderDate", o.OrderDate);
                cmd.ExecuteNonQuery();
            }
            foreach (var l in o.Lines)
            {
                if (l.Id == Guid.Empty) l.Id = Guid.NewGuid();
                l.OrderId = o.Id; // ensure FK
                InsertLine(conn, tx, l);
            }
        }
        private void InsertLine(SqlConnection conn, SqlTransaction tx, OrderLine l)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx; cmd.CommandText = "INSERT INTO OrderLines (Id,OrderId,ProductId,ProductName,Quantity,UnitPrice) VALUES (@Id,@OrderId,@ProductId,@ProductName,@Quantity,@UnitPrice)";
                cmd.Parameters.AddWithValue("@Id", l.Id);
                cmd.Parameters.AddWithValue("@OrderId", l.OrderId);
                cmd.Parameters.AddWithValue("@ProductId", l.ProductId);
                cmd.Parameters.AddWithValue("@ProductName", (object)l.ProductName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Quantity", l.Quantity);
                cmd.Parameters.AddWithValue("@UnitPrice", l.UnitPrice);
                cmd.ExecuteNonQuery();
            }
        }
        public void Delete(Guid id) { using (var conn = SqlConnectionFactory.Create()) { conn.Open(); using (var tx = conn.BeginTransaction()) { using (var cmd = conn.CreateCommand()) { cmd.Transaction = tx; cmd.CommandText = "DELETE FROM OrderLines WHERE OrderId=@Id"; cmd.Parameters.AddWithValue("@Id", id); cmd.ExecuteNonQuery(); } using (var cmd = conn.CreateCommand()) { cmd.Transaction = tx; cmd.CommandText = "DELETE FROM Orders WHERE Id=@Id"; cmd.Parameters.AddWithValue("@Id", id); cmd.ExecuteNonQuery(); } tx.Commit(); } } }
        public Order Get(Guid id) { using (var conn = SqlConnectionFactory.Create()) using (var cmd = conn.CreateCommand()) { cmd.CommandText = "SELECT Id,Code,CustomerId,OrderDate FROM Orders WHERE Id=@Id"; cmd.Parameters.AddWithValue("@Id", id); conn.Open(); using (var r = cmd.ExecuteReader()) { if (!r.Read()) return null; var o = new Order { Id = r.GetGuid(0), Code = r.IsDBNull(1) ? null : r.GetString(1), CustomerId = r.GetGuid(2), OrderDate = r.GetDateTime(3) }; o.Lines = GetLines(conn, o.Id).ToList(); return o; } } }
        private IEnumerable<OrderLine> GetLines(SqlConnection conn, Guid orderId) { using (var cmd = conn.CreateCommand()) { cmd.CommandText = "SELECT Id,OrderId,ProductId,ProductName,Quantity,UnitPrice FROM OrderLines WHERE OrderId=@OrderId"; cmd.Parameters.AddWithValue("@OrderId", orderId); using (var r = cmd.ExecuteReader()) { while (r.Read()) yield return new OrderLine { Id = r.GetGuid(0), OrderId = r.GetGuid(1), ProductId = r.GetGuid(2), ProductName = r.IsDBNull(3) ? null : r.GetString(3), Quantity = r.GetInt32(4), UnitPrice = r.GetDecimal(5) }; } } }
        public IEnumerable<Order> GetAll() { var list = new List<Order>(); using (var conn = SqlConnectionFactory.Create()) using (var cmd = conn.CreateCommand()) { cmd.CommandText = "SELECT Id,Code,CustomerId,OrderDate FROM Orders ORDER BY OrderDate DESC"; conn.Open(); using (var r = cmd.ExecuteReader()) { while (r.Read()) { list.Add(new Order { Id = r.GetGuid(0), Code = r.IsDBNull(1) ? null : r.GetString(1), CustomerId = r.GetGuid(2), OrderDate = r.GetDateTime(3) }); } } foreach (var o in list) { o.Lines = GetLines(conn, o.Id).ToList(); } } return list; }
        public void Update(Order o)
        {
            using (var conn = SqlConnectionFactory.Create())
            {
                conn.Open(); using (var tx = conn.BeginTransaction())
                {
                    using (var cmd = conn.CreateCommand()) { cmd.Transaction = tx; cmd.CommandText = "UPDATE Orders SET Code=@Code, CustomerId=@CustomerId, OrderDate=@OrderDate WHERE Id=@Id"; cmd.Parameters.AddWithValue("@Id", o.Id); cmd.Parameters.AddWithValue("@Code", (object)o.Code ?? DBNull.Value); cmd.Parameters.AddWithValue("@CustomerId", o.CustomerId); cmd.Parameters.AddWithValue("@OrderDate", o.OrderDate); cmd.ExecuteNonQuery(); } // delete lines then reinsert (simple)
                    using (var cmd = conn.CreateCommand()) { cmd.Transaction = tx; cmd.CommandText = "DELETE FROM OrderLines WHERE OrderId=@OrderId"; cmd.Parameters.AddWithValue("@OrderId", o.Id); cmd.ExecuteNonQuery(); }
                    foreach (var l in o.Lines) { if (l.Id == Guid.Empty) l.Id = Guid.NewGuid(); l.OrderId = o.Id; InsertLine(conn, tx, l); }
                    tx.Commit();
                }
            }
        }
    }
}

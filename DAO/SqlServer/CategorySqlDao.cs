using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.DAO.SqlServer
{
    public class CategorySqlDao : ICategoryDao
    {
        public void Add(Category entity)
        {
            using (var conn = SqlConnectionFactory.Create())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Categories (Id,Code,Name,Description,Active) VALUES (@Id,@Code,@Name,@Description,@Active)";
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@Code", (object)entity.Code ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Name", (object)entity.Name ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object)entity.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Active", entity.Active);
                conn.Open(); cmd.ExecuteNonQuery();
            }
        }
        public void Delete(Guid id)
        {
            using (var conn = SqlConnectionFactory.Create())
            using (var cmd = conn.CreateCommand())
            { cmd.CommandText = "DELETE FROM Categories WHERE Id=@Id"; cmd.Parameters.AddWithValue("@Id", id); conn.Open(); cmd.ExecuteNonQuery(); }
        }
        public Category Get(Guid id)
        { using (var conn = SqlConnectionFactory.Create()) using (var cmd = conn.CreateCommand()) { cmd.CommandText = "SELECT Id,Code,Name,Description,Active FROM Categories WHERE Id=@Id"; cmd.Parameters.AddWithValue("@Id", id); conn.Open(); using (var r = cmd.ExecuteReader()) { if (r.Read()) return Map(r); return null; } } }
        public IEnumerable<Category> GetAll()
        { var list = new List<Category>(); using (var conn = SqlConnectionFactory.Create()) using (var cmd = conn.CreateCommand()) { cmd.CommandText = "SELECT Id,Code,Name,Description,Active FROM Categories ORDER BY Name"; conn.Open(); using (var r = cmd.ExecuteReader()) { while (r.Read()) list.Add(Map(r)); } } return list; }
        public void Update(Category entity)
        { using (var conn = SqlConnectionFactory.Create()) using (var cmd = conn.CreateCommand()) { cmd.CommandText = "UPDATE Categories SET Code=@Code,Name=@Name,Description=@Description,Active=@Active WHERE Id=@Id"; cmd.Parameters.AddWithValue("@Id", entity.Id); cmd.Parameters.AddWithValue("@Code", (object)entity.Code ?? DBNull.Value); cmd.Parameters.AddWithValue("@Name", (object)entity.Name ?? DBNull.Value); cmd.Parameters.AddWithValue("@Description", (object)entity.Description ?? DBNull.Value); cmd.Parameters.AddWithValue("@Active", entity.Active); conn.Open(); cmd.ExecuteNonQuery(); } }
        private Category Map(IDataRecord r) => new Category { Id = r.GetGuid(0), Code = r.IsDBNull(1) ? null : r.GetString(1), Name = r.IsDBNull(2) ? null : r.GetString(2), Description = r.IsDBNull(3) ? null : r.GetString(3), Active = r.GetBoolean(4) };
    }
}

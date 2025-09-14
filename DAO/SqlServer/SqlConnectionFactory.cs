using System;
using System.Configuration;
using System.Data.SQLite;

namespace WindowsFormsApp1.DAO.SqlServer
{
    public static class SqlConnectionFactory
    {
        public static SQLiteConnection Create()
        {
            var setting = ConfigurationManager.ConnectionStrings["QLBH"]; // null nếu chưa cấu hình
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new InvalidOperationException("Chưa cấu hình connection string 'QLBH' trong App.config");
            }
            return new SQLiteConnection(setting.ConnectionString);
        }
    }
}

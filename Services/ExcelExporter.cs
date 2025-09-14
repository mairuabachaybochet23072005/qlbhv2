using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    public static class ExcelExporter
    {
        private static string Escape(string input)
        {
            if (input == null) return string.Empty;
            bool needQuote = input.Contains(',') || input.Contains('"') || input.Contains('\n') || input.Contains('\r');
            if (input.Contains('"')) input = input.Replace("\"", "\"\"");
            return needQuote ? $"\"{input}\"" : input;
        }
        // Simple CSV exporter (Excel có thể mở)
        public static void ExportProducts(string path, System.Collections.Generic.IEnumerable<Product> items)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Id,Code,Name,Price,Stock,Active");
            foreach (var p in items)
            {
                sb.AppendLine($"{p.Id},{Escape(p.Code)},{Escape(p.Name)},{p.Price},{p.Stock},{p.Active}");
            }
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        public static void ExportCustomers(string path, System.Collections.Generic.IEnumerable<Customer> items)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Id,Code,Name,Phone,Address,Active");
            foreach (var c in items)
            {
                sb.AppendLine($"{c.Id},{Escape(c.Code)},{Escape(c.Name)},{Escape(c.Phone)},{Escape(c.Address)},{c.Active}");
            }
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        public static void ExportCategories(string path, System.Collections.Generic.IEnumerable<Category> items)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Id,Code,Name,Description,Active");
            foreach (var c in items)
            {
                sb.AppendLine($"{c.Id},{Escape(c.Code)},{Escape(c.Name)},{Escape(c.Description)},{c.Active}");
            }
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }
    }
}

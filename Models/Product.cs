using System;

namespace WindowsFormsApp1.Models
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; }
        public string Name { get; set; }
        public Guid? CategoryId { get; set; }  // Liên kết Category
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool Active { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        // Navigation
        public virtual Category Category { get; set; }
    }
}

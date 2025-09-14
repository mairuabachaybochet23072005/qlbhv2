using System;
using System.Collections.Generic;
using System.Linq;

namespace WindowsFormsApp1.Models
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public virtual Customer Customer { get; set; }
        public virtual System.Collections.Generic.ICollection<OrderLine> Lines { get; set; } = new System.Collections.Generic.List<OrderLine>();
        public decimal Total => Lines.Sum(l => l.Quantity * l.UnitPrice);
    }

    public class OrderLine
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }
    }
}

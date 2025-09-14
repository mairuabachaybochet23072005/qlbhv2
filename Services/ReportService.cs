using System;
using System.Collections.Generic;
using System.Linq;
using WindowsFormsApp1.DAO;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Services
{
    public class ReportService
    {
        private readonly IOrderDao _orderDao;
        private readonly IProductDao _productDao;
        private readonly ICustomerDao _customerDao;
        public ReportService(IOrderDao orderDao, IProductDao productDao, ICustomerDao customerDao)
        { _orderDao = orderDao; _productDao = productDao; _customerDao = customerDao; }

        public IEnumerable<(DateTime Date, decimal Total)> SalesByDateRange(DateTime from, DateTime to)
        {
            return _orderDao.GetAll()
                .Where(o => o.OrderDate.Date >= from.Date && o.OrderDate.Date <= to.Date)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => (g.Key, g.Sum(o => o.Lines.Sum(l => l.Quantity * l.UnitPrice))))
                .OrderBy(t => t.Key)
                .ToList();
        }

        public IEnumerable<(string Product, int Quantity, decimal Amount)> TopProducts(DateTime from, DateTime to, int top = 10)
        {
            return _orderDao.GetAll()
                .Where(o => o.OrderDate.Date >= from.Date && o.OrderDate.Date <= to.Date)
                .SelectMany(o => o.Lines)
                .GroupBy(l => l.ProductName)
                .Select(g => new { Product = g.Key, Qty = g.Sum(x => x.Quantity), Amt = g.Sum(x => x.Quantity * x.UnitPrice) })
                .OrderByDescending(x => x.Qty)
                .Take(top)
                .Select(x => (x.Product ?? "(Không tên)", x.Qty, x.Amt))
                .ToList();
        }

        public IEnumerable<(string Customer, decimal Amount)> SalesPerCustomer(DateTime from, DateTime to)
        {
            var customers = _customerDao.GetAll().ToDictionary(c => c.Id, c => c.Name);
            return _orderDao.GetAll()
                .Where(o => o.OrderDate.Date >= from.Date && o.OrderDate.Date <= to.Date)
                .GroupBy(o => o.CustomerId)
                .Select(g => (Customer: customers.ContainsKey(g.Key) ? customers[g.Key] : "(Unknown)", Amount: g.Sum(o => o.Lines.Sum(l => l.Quantity * l.UnitPrice))))
                .OrderByDescending(t => t.Amount)
                .ToList();
        }
    }
}

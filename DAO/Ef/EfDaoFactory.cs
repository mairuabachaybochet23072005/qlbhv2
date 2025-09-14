using WindowsFormsApp1.Data.Ef;

namespace WindowsFormsApp1.DAO.Ef
{
    public class EfDaoFactory : IDaoFactory
    {
        private readonly SalesDbContext _ctx = new SalesDbContext();
        private IProductDao _products;
        private ICustomerDao _customers;
        private ICategoryDao _categories;
        private IOrderDao _orders;
        public IProductDao ProductDao => _products ?? (_products = new ProductEfDao(_ctx));
        public ICustomerDao CustomerDao => _customers ?? (_customers = new CustomerEfDao(_ctx));
        public ICategoryDao CategoryDao => _categories ?? (_categories = new CategoryEfDao(_ctx));
        public IOrderDao OrderDao => _orders ?? (_orders = new OrderEfDao(_ctx));
    }
}

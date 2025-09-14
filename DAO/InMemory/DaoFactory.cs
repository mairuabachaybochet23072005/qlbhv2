namespace WindowsFormsApp1.DAO.InMemory
{
    public class DaoFactory : IDaoFactory
    {
        private readonly DataContext _ctx = new DataContext();
        public IProductDao ProductDao => new ProductDao(_ctx);
        public ICustomerDao CustomerDao => new CustomerDao(_ctx);
        public ICategoryDao CategoryDao => new CategoryDao(_ctx);
        public IOrderDao OrderDao => new OrderDao(_ctx);
    }
}

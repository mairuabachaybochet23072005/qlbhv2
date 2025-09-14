namespace WindowsFormsApp1.DAO.SqlServer
{
    public class SqlDaoFactory : IDaoFactory
    {
        public IProductDao ProductDao => new ProductSqlDao();
        public ICustomerDao CustomerDao => new CustomerSqlDao();
        public ICategoryDao CategoryDao => new CategorySqlDao();
        public IOrderDao OrderDao => new OrderSqlDao();
    }
}

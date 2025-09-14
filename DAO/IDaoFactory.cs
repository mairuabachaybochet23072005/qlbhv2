namespace WindowsFormsApp1.DAO
{
    public interface IDaoFactory
    {
        IProductDao ProductDao { get; }
        ICustomerDao CustomerDao { get; }
        ICategoryDao CategoryDao { get; }
        IOrderDao OrderDao { get; }
    }
}

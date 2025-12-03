using StickartApp.Data;

namespace StickartApp.Repository.IRepository
{
    public interface IProductRepository
    {
        Task<Product> Create(Product category);
        Task<Product> Get(int id);
        Task<IEnumerable<Product>> GetAll();
        Task<Product> Update(Product category);
        Task<bool> Delete(int id);
    }
}

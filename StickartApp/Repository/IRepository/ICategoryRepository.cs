using StickartApp.Data;

namespace StickartApp.Repository.IRepository
{
    public interface ICategoryRepository
    {
        Task<Category> Create(Category category);
        Task<Category> Get(int id);
        Task<IEnumerable<Category>> GetAll();
        Task<Category> Update(Category category);
        Task<bool> Delete(int id);
    }
}

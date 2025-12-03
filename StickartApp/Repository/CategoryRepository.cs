using Microsoft.EntityFrameworkCore;
using StickartApp.Data;
using StickartApp.Repository.IRepository;

namespace StickartApp.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _db;
        public CategoryRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<Category> Create(Category category)
        {
           await _db.Categories.AddAsync(category);
           await _db.SaveChangesAsync();
            return category;

        }

        public async Task<bool> Delete(int id)
        {
           var obj =await _db.Categories.FindAsync(id);
            if (obj == null)
                return false;
            _db.Categories.Remove(obj);
           await _db.SaveChangesAsync();
            return true;
        }

        public async Task<Category> Get(int id)
        {
           var obj =await _db.Categories.FindAsync(id);
            if (obj == null)
                return null;
            return obj;
        }

        public async Task<IEnumerable<Category>> GetAll()
        {
            var objList =await _db.Categories.ToListAsync();
            return objList;
        }

        public async Task<Category> Update(Category category)
        {
            var obj =await _db.Categories.FindAsync(category.Id);
            if (obj == null)
                return null;
            obj.Name = category.Name;
            _db.Categories.Update(obj);
           await _db.SaveChangesAsync();
            return obj;
        }
    }
}

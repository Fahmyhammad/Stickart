using Microsoft.EntityFrameworkCore;
using StickartApp.Data;
using StickartApp.Repository.IRepository;

namespace StickartApp.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _hostEnvironment;
        public ProductRepository(ApplicationDbContext db, IWebHostEnvironment hostEnvironment)
        {
            _db = db;
            _hostEnvironment = hostEnvironment;
        }
        public async Task<Product> Create(Product product)
        {
            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();
            return product;

        }

        public async Task<bool> Delete(int id)
        {
            var obj = await _db.Products.FindAsync(id);
            var imagePath = Path.Combine(_hostEnvironment.WebRootPath, obj.ImageUrl.TrimStart('/'));
            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);
            }
            if (obj == null)
                return false;
            _db.Products.Remove(obj);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<Product> Get(int id)
        {
            var obj = await _db.Products.FindAsync(id);
            if (obj == null)
                return null;
            return obj;
        }

        public async Task<IEnumerable<Product>> GetAll()
        {
            var objList = await _db.Products.OrderByDescending(x=>x.Id).Include(x=>x.Category).ToListAsync();
            return objList;
        }

        public async Task<Product> Update(Product product)
        {
            var obj = await _db.Products.FindAsync(product.Id);
            if (obj == null)
                return null;
            obj.Name = product.Name;
            obj.Description = product.Description;
            obj.Price = product.Price;
            obj.CategoryId = product.CategoryId;
            obj.ImageUrl = product.ImageUrl; 
            obj.SpecialTag = product.SpecialTag;
            _db.Products.Update(obj);
            await _db.SaveChangesAsync();
            return obj;
        }
    }
}

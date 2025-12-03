using Microsoft.EntityFrameworkCore;
using StickartApp.Data;
using StickartApp.Repository.IRepository;

namespace StickartApp.Repository
{
    public class ShoppingCartRepository : IShoppingCartRepository
    {
        private readonly ApplicationDbContext _context;

        public ShoppingCartRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ClearCartAsync(string? userId)
        {
            var cartItems = await _context.ShoppingCards.Where(x => x.UserId == userId).ToListAsync();
            _context.ShoppingCards.RemoveRange(cartItems);
            return await _context.SaveChangesAsync() > 0 ;
        }

        public async Task<IEnumerable<ShoppingCard>> GetAllAsync(string? userId)
        {
            return await _context.ShoppingCards.Where(x=>x.UserId == userId).Include(x=>x.Product).ToListAsync();
        }

        public async Task<int> GetCartItemCountAsync(string? userId)
        {
            int cartCount = 0;
            var cartItems = await _context.ShoppingCards.Where(x => x.UserId == userId).ToListAsync();

            foreach (var item in cartItems)
            {
                cartCount += item.Count;
            }
            return cartCount;
        }

        public async Task<bool> UpdateCartAsync(string userId, int productId, int updateBy)
        {
            if (string.IsNullOrEmpty(userId))
                return false;
            var cart = await _context.ShoppingCards.FirstOrDefaultAsync(x => x.UserId == userId && x.ProductId == productId);
            if (cart == null)
            {
                cart = new ShoppingCard
                {
                    UserId = userId,
                    ProductId = productId,
                    Count = updateBy
                };
                await _context.ShoppingCards.AddAsync(cart);
            }
            else
            {
                cart.Count += updateBy;
                if (cart.Count <= 0)
                {
                    _context.ShoppingCards.Remove(cart);
                }
            }
            return await _context.SaveChangesAsync() > 0;
        }
    }
}

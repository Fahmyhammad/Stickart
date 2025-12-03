using StickartApp.Data;

namespace StickartApp.Repository.IRepository
{
    public interface IShoppingCartRepository
    {
        Task<bool> UpdateCartAsync(string userId, int productId,int updateBy);
        Task<IEnumerable<ShoppingCard>> GetAllAsync(string? userId);
        Task<bool> ClearCartAsync(string? userId);

        Task<int> GetCartItemCountAsync(string? userId);
    }
}

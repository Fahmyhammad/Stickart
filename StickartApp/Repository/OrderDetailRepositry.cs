using StickartApp.Data;
using StickartApp.Repository.IRepository;

namespace StickartApp.Repository
{
    public class OrderDetailRepositry : IOrderDetailRepositry
    {
        private readonly ApplicationDbContext _context;

        public OrderDetailRepositry(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddRangeAsync(IEnumerable<OrderDetail> details)
        {
            await _context.OrderDetails.AddRangeAsync(details);
            await _context.SaveChangesAsync();
        }
    }
}

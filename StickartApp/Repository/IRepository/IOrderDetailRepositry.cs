using StickartApp.Data;

namespace StickartApp.Repository.IRepository
{
    public interface IOrderDetailRepositry
    {
        Task AddRangeAsync(IEnumerable<OrderDetail> details);

    }
}

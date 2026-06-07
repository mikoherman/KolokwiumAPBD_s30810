using Kolokwium.Data;
using Kolokwium.DTOs;
using Kolokwium.Entities;

namespace Kolokwium.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _appDbContext;
    public DbService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }
    public async Task<OrderInfoDto> GetOrderInformationById(int id)
    {
        var anyOrder = _appDbContext.Orders.Any(o => o.OrderId == id);
        if (!anyOrder)
            return null;
        
    }

    public async Task<bool> UpdateOrder(Order order)
    {
        throw new NotImplementedException();
    }
}


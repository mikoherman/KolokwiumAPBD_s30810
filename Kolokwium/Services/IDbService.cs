using Kolokwium.DTOs;
using Kolokwium.Entities;

namespace Kolokwium.Services;

public interface IDbService
{
    public Task<OrderInfoDto> GetOrderInformationById(int id);
    public Task<bool> UpdateOrder(Order order);
}


using StockManagement_WebAPI.Models;

namespace StockManagement_WebAPI.Repositories
{
    public interface IPeripheralRepository
    {
        Task<IEnumerable<Peripheral>> GetAllPeripheralsAsync();
        Task<Peripheral> GetPeripheralByIdAsync(int id);
        Task AddPeripheralAsync(Peripheral peripheral);
        Task UpdatePeripheralAsync(Peripheral peripheral);
        Task DeletePeripheralAsync(int id);

    }
}

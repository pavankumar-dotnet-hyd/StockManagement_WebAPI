using Microsoft.EntityFrameworkCore;
using StockManagement_WebAPI.Models;

namespace StockManagement_WebAPI.Repositories
{
    public class PeripheralRepository : IPeripheralRepository
    {
        private readonly AppDbContext _context;
        public PeripheralRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddPeripheralAsync(Peripheral peripheral)
        {
           await _context.Peripheral.AddAsync(peripheral);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePeripheralAsync(int id)
        {
            var peripheral=await GetPeripheralByIdAsync(id);
           _context.Peripheral.Remove(peripheral);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Peripheral>> GetAllPeripheralsAsync()
        {

            return await _context.Peripheral.ToListAsync();
        }

        public async Task<Peripheral> GetPeripheralByIdAsync(int id)
        {
            var peripheral = await _context.Peripheral.FirstOrDefaultAsync(i=>i.Id==id);
            return peripheral;
        }

        public async Task UpdatePeripheralAsync(Peripheral peripheral)
        {
            //_context.Peripheral.Update(peripheral);
            //await _context.SaveChangesAsync();
            var existingPeripheral = await GetPeripheralByIdAsync(peripheral.Id);
            if (existingPeripheral != null)
            {
                existingPeripheral.Name = peripheral.Name;
                existingPeripheral.Category = peripheral.Category;
                existingPeripheral.Price = peripheral.Price;
                existingPeripheral.QuantityInStock = peripheral.QuantityInStock;
                existingPeripheral.AddedDate = peripheral.AddedDate;
                await _context.SaveChangesAsync();
            }

        }
    }
}

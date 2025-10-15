using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockManagement_WebAPI.Models;
using StockManagement_WebAPI.Repositories;

namespace StockManagement_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeripheralController : ControllerBase
    {
        private readonly IPeripheralRepository _repo;
        public PeripheralController(IPeripheralRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var peripherals = await _repo.GetAllPeripheralsAsync();
            return Ok(peripherals);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var peripheral = await _repo.GetPeripheralByIdAsync(id);
            if(peripheral==null)
            {
                return NotFound();
            }
            return Ok(peripheral);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PeripheralDto peripheralDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            Peripheral peripheral = new Peripheral
            {
                
                Name = peripheralDto.Name,
                Category = peripheralDto.Category,
                QuantityInStock = peripheralDto.QuantityInStock,
                Price = peripheralDto.Price,
                AddedDate = DateTime.Now,
            };
            await _repo.AddPeripheralAsync(peripheral);
            return Ok();
        }

        [HttpPut("{id:int}")]
        public async  Task<IActionResult> Put(int id,[FromBody] PeripheralDto peripheralDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var isExists=await _repo.GetPeripheralByIdAsync(id);
            if(isExists==null)
            {
                return NotFound();
            }
            var peripheral = new Peripheral
            {

                Name = peripheralDto.Name,
                Category = peripheralDto.Category,
                QuantityInStock = peripheralDto.QuantityInStock,
                Price = peripheralDto.Price,
                AddedDate = DateTime.Now,
            };

            await _repo.UpdatePeripheralAsync(peripheral);
            return Ok();
        }
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isExists = await _repo.GetPeripheralByIdAsync(id);
            if(isExists==null)
            {
                return NotFound();
            }
            await _repo.DeletePeripheralAsync(id);
            return Ok();
        }

    }
}

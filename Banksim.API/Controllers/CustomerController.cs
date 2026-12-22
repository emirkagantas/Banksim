using BankSim.API.Extensions;
using BankSim.Application.DTOs;
using BankSim.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankSim.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomerController(ICustomerService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Yönetici rolü olmadığı için herkes yalnızca kendi kaydını görür.
            var customers = await _service.GetAllAsync();
            return Ok(customers.Where(c => User.IsCustomer(c.Id)));
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if (!User.IsCustomer(id))
                return Forbid();

            var customer = await _service.GetByIdAsync(id);
            if (customer == null)
                return NotFound(new { message = "Müşteri bulunamadı." });
            return Ok(customer);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto)
        {
          
            await _service.AddAsync(dto);
            return Ok(dto); 
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerDto dto)
        {
            if (!User.IsCustomer(id))
                return Forbid();

            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!User.IsCustomer(id))
                return Forbid();

            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}

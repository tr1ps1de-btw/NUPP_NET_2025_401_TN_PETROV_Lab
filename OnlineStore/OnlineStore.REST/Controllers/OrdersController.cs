using Microsoft.AspNetCore.Mvc;
using OnlineStore.Common;
using OnlineStore.Infrastructure.Models;

namespace OnlineStore.REST.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly ICrudServiceAsync<OrderModel> _service;

        public OrdersController(ICrudServiceAsync<OrderModel> service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var order = await _service.ReadAsync(id);
            if (order == null) return NotFound(); 
            return Ok(order);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _service.ReadAllAsync();
            return Ok(orders); 
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderModel model)
        {
            model.CreatedAt = DateTime.Now;
            var result = await _service.CreateAsync(model);
            if (result)
                return Created("", model); 

            return BadRequest();
        }
    }
}
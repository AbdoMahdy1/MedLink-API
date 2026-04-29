using Core.Entities;
using Core.RepositoryInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
namespace WebAPI.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
       private readonly IOrderRepository orderRepo;
        private readonly INurseRepository nurseRepo;
        public OrderController(IOrderRepository orderRepository, INurseRepository nurseRepository)
        {
            orderRepo = orderRepository;
            nurseRepo = nurseRepository;
        }

        [HttpGet("Get-Order-By-Id/{id:alpha}")]
        public IActionResult GetById(string id)
        {
            var order = orderRepo.GetById(id);
            if (order != null)
            {
                return Ok(order);
            }
            return NotFound();
        }

        [HttpGet("Get-All-Orders-By-Nurse-Id/{id:alpha}")]
        public IActionResult Get(string id)
        {
            var nurse = nurseRepo.GetById(id);
            if (nurse != null)
            {
                var orders = orderRepo.GetAllByNurseId(id);
                return Ok(orders);
            }
            return NotFound();
        }

        [HttpPost("Add-Order")]
        public IActionResult Create(Order order)
        {
            if (order != null)
            {
                orderRepo.Add(order);
                return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
            }
            return BadRequest();
        }

        [HttpPut("Edit-Order-info/{id:alpha}")]
        public IActionResult Update(Order NewOrder)
        {
            var order = orderRepo.GetById(NewOrder.Id);
            if (order != null)
            {
                orderRepo.Update(NewOrder);
                return NoContent();
            }
            return NotFound();
        }
    }
}

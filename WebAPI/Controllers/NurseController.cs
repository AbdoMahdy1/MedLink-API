using Core.Entities;
using Core.RepositoryInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NurseController : ControllerBase
    {
        private readonly INurseRepository nurseRepo;
        private readonly IOrderRepository orderRepo;
        public NurseController(INurseRepository nurseRepository, IOrderRepository orderRepo)
        {
            nurseRepo = nurseRepository;
            this.orderRepo = orderRepo;
        }

        [HttpGet("Get-All-Nurses")]
        public IActionResult GetAll()
        {
            var nurses = nurseRepo.GetAll();
            return Ok(nurses);
        }

        [HttpGet("Get-Nurse-By-Id/{id:alpha}")]
        public IActionResult GetById(string id)
        {
            Nurse nurse = nurseRepo.GetById(id);

            if (nurse != null)
            {
                return Ok(nurse);
            }

            return NotFound();
        }

        [HttpGet("Get-Nurse-By-Name/{name:alpha}")]
        public IActionResult GetByName(string name)
        {
            Nurse nurse = nurseRepo.GetByName(name);
            if (nurse != null)
            {
                return Ok(nurse);
            }
            return NotFound();
        }

        [HttpPost("Add-Nurse")]
        public IActionResult Create(Nurse nurse)
        {
            if (nurse != null)
            {
                nurseRepo.Add(nurse);
                return CreatedAtAction(nameof(GetById), new { id = nurse.Id }, nurse);
            }
            return BadRequest();
        }

        [HttpPut("Edit-Nurse-info/{id:alpha}")]
        public IActionResult Update(Nurse newnurse)
        {
            var nurse = nurseRepo.GetById(newnurse.Id);
            if (nurse != null)
            {
                nurseRepo.Update(newnurse);
                return NoContent();
            }
            return NotFound();
        }
    }
}

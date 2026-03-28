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

        public IActionResult GetAll()
        {
            var nurses = nurseRepo.GetAll();
            return Ok(nurses);
        }
    }
}

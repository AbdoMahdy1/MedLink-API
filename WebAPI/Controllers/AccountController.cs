using Core.Entities;
using Core.RepositoryInterfaces;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly INurseRepository nurseRepository;
        private readonly IPatientRepository patientRepository;
        private readonly IConfiguration configuration;

        public AccountController(UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            INurseRepository nurseRepository,
            IPatientRepository patientRepository,
            IConfiguration configuration)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.nurseRepository = nurseRepository;
            this.patientRepository = patientRepository;
            this.configuration = configuration;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto payload)
        {
            var userExists = await userManager.FindByEmailAsync(payload.Email);

            if (userExists != null)
            {
                return BadRequest($"User {payload.Email} is already exist");
            }

            AppUser newUser = new AppUser()
            {
                UserName = payload.Username,
                Name = payload.Name,
                Email = payload.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
            };

            var result = await userManager.CreateAsync(newUser, payload.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return BadRequest(ModelState);
            }

            return Created(nameof(Register), "User created");
        }

        [HttpPost("Register/Patient")]
        public async Task<IActionResult> PatientRegister([FromBody] PatientRegisterDto payload)
        {
            var userExists = await userManager.FindByEmailAsync(payload.Email);
            if (userExists != null)
            {
                return BadRequest($"User {payload.Email} is already exist");
            }
            AppUser newUser = new AppUser()
            {
                UserName = payload.Username,
                Name = payload.Name,
                Email = payload.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
            };
            var result = await userManager.CreateAsync(newUser, payload.Password);
            if (!result.Succeeded)
            {
                return BadRequest("User couldn't be created!");
            }

            await userManager.AddToRoleAsync(newUser, "Patient");

            // Create a new patient and associate it with the user
            Patient newPatient = new Patient()
            {
                Id = newUser.Id,
                Name = payload.Name,
                Email = payload.Email,
                Age = payload.Age,
                Gender = payload.Gender,
                Address = payload.Address,
                PhoneNumber = payload.PhoneNumber,
            };
            patientRepository.Add(newPatient);
            return Created(nameof(PatientRegister), "Patient registered successfully");
        }

        [HttpPost("Register/Nurse")]
        public async Task<IActionResult> NurseRegister([FromBody] NurseRegisterDto payload)
        {
            var userExists = await userManager.FindByEmailAsync(payload.Email);
            if (userExists != null)
            {
                return BadRequest($"User {payload.Email} is already exist");
            }
            AppUser newUser = new AppUser()
            {
                UserName = payload.Username,
                Name = payload.Name,
                Email = payload.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
            };
            var result = await userManager.CreateAsync(newUser, payload.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return BadRequest(ModelState);
            }

            await userManager.AddToRoleAsync(newUser, "Nurse");

            // Create a new patient and associate it with the user
            Nurse newNurse = new Nurse()
            {
                Id = newUser.Id,
                Name = payload.Name,
                Email = payload.Email,
                Age = payload.Age,
                Gender = payload.Gender,
                Address = payload.Address,
                PhoneNumber = payload.PhoneNumber,
                Experience = payload.Experience,
                Description = payload.Description,
            };
            nurseRepository.Add(newNurse);
            return Created(nameof(NurseRegister), "Nurse registered successfully");
        }

        [HttpGet("GetByEmail")]
        public async Task<IActionResult> GetByEmail(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return NotFound($"User with email {email} not found");
            }
            return Ok(user);
        }
    }
}

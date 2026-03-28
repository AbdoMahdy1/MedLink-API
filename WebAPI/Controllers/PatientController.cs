using Core.Entities;
using Core.RepositoryInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepository patientRepo;
        
        public PatientController(IPatientRepository patientRepository)
        {
            patientRepo = patientRepository;
        }

        [HttpGet("{id:string}")]
        public IActionResult GetById(string id)
        {
            Patient patient = patientRepo.GetById(id);
            if(patient != null)
            {
                return Ok(patient);
            }
            return NotFound();
        }

        [HttpGet("{Name:alpha}")]
        public IActionResult GetByName(string name)
        {
            Patient patient = patientRepo.GetByUsername(name);
            if(patient != null)
            {
                return Ok(patient);
            }
            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Patient patient)
        {
            if (patient != null)
            {
                patientRepo.Add(patient);
                return CreatedAtAction(nameof(GetById), new {id = patient.Id}, patient);
            }
            return BadRequest();
        }

        [HttpPut("{id:alpha}")]
        public IActionResult Update(Patient NewPatient)
        {
            var patient = patientRepo.GetById(NewPatient.Id);
            if (patient != null)
            {
                patient.Name = NewPatient.Name;
                patient.PhoneNumber = NewPatient.PhoneNumber;
                patient.Email = NewPatient.Email;
                patient.Address = NewPatient.Address;

                patientRepo.Update(patient);
                
                return NoContent();
            }
            return NotFound();
        }
    }
}

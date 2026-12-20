using MediCore.Interfaces;
using MediCore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MediCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _doctorService.GetAllDoctorsAsync();
            return Ok(doctors);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);
            if(doctor == null)
            {
                return NotFound("Doctor not found");
            }
            return Ok(doctor);
        }

        [HttpPost]
        public async Task<IActionResult> AddDoctor(Doctor doctor)
        {
            var newDoctor = await _doctorService.AddDoctorAsync(doctor);
            return Ok(newDoctor);
        }


        [HttpPut]
        public async Task<IActionResult> UpdateDoctor(int id, Doctor doctor)
        {
            var result = await _doctorService.UpdateDoctorAsync(id, doctor);
            if(!result)
            {
                return NotFound("Doctor not found");
            }
            return Ok("Doctor updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var result = await _doctorService.DeleteDoctorAsync(id);
            if(!result)
            {
                return NotFound("Doctor not found");
            }

            return Ok("Doctor deleted successfuly");
        }


    }
}

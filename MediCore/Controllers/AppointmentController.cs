using MediCore.Interfaces;
using MediCore.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointmetnts = await _appointmentService.GetAllAppointmentsAsync();
            return Ok(appointmetnts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAppointmentById(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return NotFound("Appointment not found.");
            }

            return Ok(appointment);
        }

        [HttpPost]
        public async Task<IActionResult> AddAppointment(Appointment appointment)
        {
            var newAppointment = await _appointmentService.AddAppointmentAsync(appointment);
            if (newAppointment == null)
            {
                return NotFound("Appointment not added");
            }

            return Ok(newAppointment);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAppointment(int id, Appointment appointment)
        {
            var result = await _appointmentService.UpdateAppointmentAsync(id,appointment);
            if(!result)
            {
                return NotFound("Appointment was not updated.");
            }

            return Ok("Appointment was updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var result = await _appointmentService.DeleteAppointmentAsync(id);
            if(!result)
            {
                return NotFound("Appointment was not found.");
            }

            return Ok("Appointment was deleted successfully.");
        }
    }
}

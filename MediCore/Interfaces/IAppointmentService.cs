using MediCore.DTOs.Appointment;
using MediCore.Models;

namespace MediCore.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentResponseDTO>> GetAllAppointmentsAsync();

        Task<AppointmentResponseDTO?> GetAppointmentByIdAsync(int id);

        Task<AppointmentResponseDTO> AddAppointmentAsync(Appointment appointment);

        Task<bool> UpdateAppointmentAsync(int id, Appointment appointment);

        Task<bool> DeleteAppointmentAsync(int id);
    }
}

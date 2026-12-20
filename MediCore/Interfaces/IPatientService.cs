using MediCore.Models;

namespace MediCore.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<Patient>> GetAllPatientAsync();

        Task<Patient?> GetPatientByIdAsync(int id);

        Task<Patient> AddPatientAsync(Patient patient);

        Task<bool> UpdatePatientAsync(int id, Patient patient);

        Task<bool> DeletePatientAsync(int id);
    }
}

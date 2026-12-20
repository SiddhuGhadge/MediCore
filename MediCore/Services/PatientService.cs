using MediCore.Data;
using MediCore.Interfaces;
using MediCore.Models;
using Microsoft.EntityFrameworkCore;

namespace MediCore.Services
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _context;

        public PatientService(ApplicationDbContext context)
        {
            _context = context;
        }
           
        public async Task<IEnumerable<Patient>> GetAllPatientAsync()
        {
            return await _context.Patients.ToListAsync();
        }

        public async Task<Patient> GetPatientByIdAsync(int id)
        {
            return await _context.Patients.FindAsync(id);
        }

        public async Task<Patient> AddPatientAsync(Patient patient)
        {
            await _context.Patients.AddAsync(patient);
            _context.SaveChanges();
            return patient;
        }

        public async Task<bool> UpdatePatientAsync(int id, Patient patient)
        {
            var existingPatient = await _context.Patients.FindAsync(id);
            if(existingPatient == null)
            {
                return false;
            }

            existingPatient.Name = patient.Name;
            existingPatient.Age = patient.Age;
            existingPatient.Gender = patient.Gender;
            existingPatient.Phone = patient.Phone;
            existingPatient.Address = patient.Address;

            _context.SaveChanges();

            return true;

        }

        public async Task<bool> DeletePatientAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if(patient == null)
            {
                return false;
            }

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}

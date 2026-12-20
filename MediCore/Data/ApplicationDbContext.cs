using MediCore.Models;
using Microsoft.EntityFrameworkCore;

namespace MediCore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {

        }

        DbSet<Patient> Patients { get; set; }
    }
}

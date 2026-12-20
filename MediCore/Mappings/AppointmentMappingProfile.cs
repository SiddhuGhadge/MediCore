using AutoMapper;
using MediCore.DTOs.Appointment;
using MediCore.Models;
namespace MediCore.Mappings
{
    public class AppointmentMappingProfile : Profile
    {
        public AppointmentMappingProfile()
        {
            CreateMap<Appointment, AppointmentResponseDTO>()
                .ForMember(dest => dest.PatientName,
                    opt => opt.MapFrom(src => src.Patient.Name))
                .ForMember(dest => dest.DoctorName,
                    opt => opt.MapFrom(src => src.Doctor.Name));
        }
    }
}
                

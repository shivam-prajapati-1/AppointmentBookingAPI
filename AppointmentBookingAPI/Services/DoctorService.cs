using AppointmentBookingAPI.DTOs;
using AppointmentBookingAPI.Models;
using AppointmentBookingAPI.Repositories.Interfaces;

namespace AppointmentBookingAPI.Services
{
    public class DoctorService
    {
        private readonly IDoctorRepository _repo;

        public DoctorService(IDoctorRepository repo)
        {
            _repo = repo;
        }

        public async Task AddDoctor(DoctorDto dto)
        {
            var doctor = new Doctor
            {
                Name = dto.Name,
                Specialization = dto.Specialization,
                Email = dto.Email
            };

            await _repo.AddDoctor(doctor);
        }
    }
}
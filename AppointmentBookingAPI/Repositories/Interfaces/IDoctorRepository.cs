using AppointmentBookingAPI.Models;

namespace AppointmentBookingAPI.Repositories.Interfaces
{
    public interface IDoctorRepository
    {
        Task AddDoctor(Doctor doctor);
    }
}
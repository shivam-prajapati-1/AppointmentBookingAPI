using AppointmentBookingAPI.Models;

namespace AppointmentBookingAPI.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByEmail(string email);
    }
}
using AppointmentBookingAPI.Models;

namespace AppointmentBookingAPI.Repositories.Interfaces
{
    public interface ISlotRepository
    {
        Task AddSlot(AppointmentSlot slot);
    }
}
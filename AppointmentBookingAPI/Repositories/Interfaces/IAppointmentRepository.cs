using AppointmentBookingAPI.Models;

namespace AppointmentBookingAPI.Repositories.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<bool> IsSlotBooked(int slotId);
        Task BookAppointment(Appointment appointment);
        Task MarkSlotBooked(int slotId);
    }
}
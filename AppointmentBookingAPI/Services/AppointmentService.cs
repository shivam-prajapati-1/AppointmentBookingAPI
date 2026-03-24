using AppointmentBookingAPI.DTOs;
using AppointmentBookingAPI.Models;
using AppointmentBookingAPI.Repositories.Interfaces;
using System.Security.Claims;

namespace AppointmentBookingAPI.Services
{
    public class AppointmentService
    {
        private readonly IAppointmentRepository _repo;

        public AppointmentService(IAppointmentRepository repo)
        {
            _repo = repo;
        }

        public async Task<string> BookAppointment(AppointmentDto dto, ClaimsPrincipal user)
        {
            var userId = int.Parse(user.FindFirst("Id")!.Value);

           
            var isBooked = await _repo.IsSlotBooked(dto.SlotId);

            if (isBooked)
                return "Slot already booked";

            var appointment = new Appointment
            {
                UserId = userId,
                DoctorId = dto.DoctorId,
                SlotId = dto.SlotId,
                BookingDate = DateTime.Now
            };

            await _repo.BookAppointment(appointment);
            await _repo.MarkSlotBooked(dto.SlotId);

            return "Appointment booked successfully";
        }
    }
}
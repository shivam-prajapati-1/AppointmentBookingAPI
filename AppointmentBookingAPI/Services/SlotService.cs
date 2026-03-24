using AppointmentBookingAPI.DTOs;
using AppointmentBookingAPI.Models;
using AppointmentBookingAPI.Repositories.Interfaces;

namespace AppointmentBookingAPI.Services
{
    public class SlotService
    {
        private readonly ISlotRepository _repo;

        public SlotService(ISlotRepository repo)
        {
            _repo = repo;
        }

        public async Task AddSlot(SlotDto dto)
        {
            var slot = new AppointmentSlot
            {
                DoctorId = dto.DoctorId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                IsBooked = false
            };

            await _repo.AddSlot(slot);
        }
    }
}
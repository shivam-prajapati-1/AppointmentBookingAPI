namespace AppointmentBookingAPI.DTOs
{
    public class SlotDto
    {
        public int DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
namespace AppointmentBookingAPI.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int DoctorId { get; set; }
        public int SlotId { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
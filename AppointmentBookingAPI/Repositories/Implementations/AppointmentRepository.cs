using AppointmentBookingAPI.Data;
using AppointmentBookingAPI.Models;
using AppointmentBookingAPI.Repositories.Interfaces;
using Dapper;

namespace AppointmentBookingAPI.Repositories.Implementations
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly DbConnection _db;

        public AppointmentRepository(DbConnection db)
        {
            _db = db;
        }

        public async Task<bool> IsSlotBooked(int slotId)
        {
            using var conn = _db.CreateConnection();

            var query = "SELECT IsBooked FROM AppointmentSlots WHERE Id = @Id";

            return await conn.QueryFirstOrDefaultAsync<bool>(query, new { Id = slotId });
        }

        public async Task BookAppointment(Appointment appointment)
        {
            using var conn = _db.CreateConnection();

            var query = @"INSERT INTO Appointments (UserId, DoctorId, SlotId, BookingDate)
                          VALUES (@UserId, @DoctorId, @SlotId, @BookingDate)";

            await conn.ExecuteAsync(query, appointment);
        }

        public async Task MarkSlotBooked(int slotId)
        {
            using var conn = _db.CreateConnection();

            var query = "UPDATE AppointmentSlots SET IsBooked = 1 WHERE Id = @Id";

            await conn.ExecuteAsync(query, new { Id = slotId });
        }
    }
}
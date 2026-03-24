using AppointmentBookingAPI.Data;
using AppointmentBookingAPI.Models;
using AppointmentBookingAPI.Repositories.Interfaces;
using Dapper;

namespace AppointmentBookingAPI.Repositories.Implementations
{
    public class SlotRepository : ISlotRepository
    {
        private readonly DbConnection _db;

        public SlotRepository(DbConnection db)
        {
            _db = db;
        }

        public async Task AddSlot(AppointmentSlot slot)
        {
            using var conn = _db.CreateConnection();

            var query = @"INSERT INTO AppointmentSlots 
                          (DoctorId, StartTime, EndTime, IsBooked)
                          VALUES (@DoctorId, @StartTime, @EndTime, 0)";

            await conn.ExecuteAsync(query, slot);
        }
    }
}
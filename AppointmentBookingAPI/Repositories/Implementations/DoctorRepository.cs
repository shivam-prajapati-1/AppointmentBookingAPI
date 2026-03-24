using AppointmentBookingAPI.Data;
using AppointmentBookingAPI.Models;
using AppointmentBookingAPI.Repositories.Interfaces;
using Dapper;

namespace AppointmentBookingAPI.Repositories.Implementations
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly DbConnection _db;

        public DoctorRepository(DbConnection db)
        {
            _db = db;
        }

        public async Task AddDoctor(Doctor doctor)
        {
            using var conn = _db.CreateConnection();

            var query = @"INSERT INTO Doctors (Name, Specialization, Email)
                          VALUES (@Name, @Specialization, @Email)";

            await conn.ExecuteAsync(query, doctor);
        }
    }
}
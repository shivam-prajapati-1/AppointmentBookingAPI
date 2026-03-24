using AppointmentBookingAPI.Data;
using AppointmentBookingAPI.Models;
using AppointmentBookingAPI.Repositories.Interfaces;
using Dapper;

namespace AppointmentBookingAPI.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly DbConnection _db;

        public UserRepository(DbConnection db)
        {
            _db = db;
        }

        public async Task<User> GetByEmail(string email)
        {
            using var conn = _db.CreateConnection();

            var query = @"SELECT Id, Name, Email, Password, Role 
                          FROM Users 
                          WHERE LOWER(Email) = LOWER(@Email)";

            return await conn.QueryFirstOrDefaultAsync<User>(query, new { Email = email });
        }
    }
}   
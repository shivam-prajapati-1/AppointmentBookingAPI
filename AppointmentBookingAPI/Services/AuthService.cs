using AppointmentBookingAPI.DTOs;
using AppointmentBookingAPI.Repositories.Interfaces;
using AppointmentBookingAPI.Helpers;

namespace AppointmentBookingAPI.Services
{
    public class AuthService
    {
        private readonly IUserRepository _repo;
        private readonly JwtHelper _jwt;

        public AuthService(IUserRepository repo, JwtHelper jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<string> Login(LoginDto dto)
        {
            var user = await _repo.GetByEmail(dto.Email);

            if (user == null)
                throw new Exception("User not found");

            if (user.Password.Trim() != dto.Password.Trim())
                throw new Exception("Invalid credentials");

            return _jwt.GenerateToken(user);
        }
    }
}
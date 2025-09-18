using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.Models;

namespace DeptCorrespondenceSystem.Repositories
{
    public class UserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

       
        public void Add(User user)
        {
            try
            {
                _context.Users.Add(user);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }
        }


        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public User? GetById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.UserId == id);
        }

        public List<User> GetByRole(string role)
        {
            return _context.Users
                .Where(u => u.Role == role && u.IsActive)
                .ToList();
        }
        public void Update(User user)
        {
            try
            {
                _context.Users.Update(user);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        public void UpdateProfile(User user)
        {
            var existing = _context.Users.FirstOrDefault(u => u.UserId == user.UserId);
            if (existing == null) throw new Exception("User not found");

            if (!string.IsNullOrEmpty(user.Phone))
                existing.Phone = user.Phone;

            if (!string.IsNullOrEmpty(user.PasswordHash))
                existing.PasswordHash = user.PasswordHash;

            _context.SaveChanges();
        }



        public void UpdateProfile(int id, string email, string phone, string? passwordHash)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                throw new Exception("User not found.");

            user.Email = email;
            user.Phone = phone;

            if (!string.IsNullOrWhiteSpace(passwordHash))
            {
                // 🚨 In production: hash password here!
                user.PasswordHash = passwordHash;
            }

            _context.SaveChanges();
        }
    }
}

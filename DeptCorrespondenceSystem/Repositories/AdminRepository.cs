using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DeptCorrespondenceSystem.Repositories
{
    public class AdminRepository
    {
        private readonly AppDbContext _context;

        public AdminRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<User> GetAll() =>
            _context.Users.ToList();

        public User? GetById(int id) =>
            _context.Users.FirstOrDefault(u => u.UserId == id);

        public List<User> GetByRole(string role) =>
            _context.Users.Where(u => u.Role == role).ToList();

        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void Update(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }

        public void Save() => _context.SaveChanges();
    }
}

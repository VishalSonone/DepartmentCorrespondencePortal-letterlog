using DeptCorrespondenceSystem.Models;
using DeptCorrespondenceSystem.Repositories;

namespace DeptCorrespondenceSystem.Services
{
    public class AdminService
    {
        private readonly AdminRepository _repo;

        public AdminService(AdminRepository repo)
        {
            _repo = repo;
        }

        public List<User> GetAll()
        {
            var users = _repo.GetAll();
            if (users == null || users.Count == 0)
                throw new Exception("No users found.");
            return users;
        }

        public User GetById(int id)
        {
            var user = _repo.GetById(id);
            if (user == null) throw new Exception($"User with ID {id} not found.");
            return user;
        }

        public List<User> GetByRole(string role)
        {
            var users = _repo.GetByRole(role);
            if (users == null || users.Count == 0)
                throw new Exception($"No users found with role {role}.");
            return users;
        }

        public void Add(User user)
        {
            // Check unique email & phone
            if (_repo.GetAll().Any(u => u.Email == user.Email))
                throw new Exception("Email already exists.");
            if (_repo.GetAll().Any(u => u.Phone == user.Phone))
                throw new Exception("Phone already exists.");

            user.CreatedOn = DateTime.UtcNow;
            _repo.Add(user);
        }

        public void Update(int id, User updatedUser)
        {
            var existing = _repo.GetById(id);
            if (existing == null) throw new Exception("User not found.");

            if (_repo.GetAll().Any(u => u.Email == updatedUser.Email && u.UserId != id))
                throw new Exception("Email already exists.");
            if (_repo.GetAll().Any(u => u.Phone == updatedUser.Phone && u.UserId != id))
                throw new Exception("Phone already exists.");

            existing.Name = updatedUser.Name;
            existing.Email = updatedUser.Email;
            existing.Phone = updatedUser.Phone;
            existing.Role = updatedUser.Role;
            existing.IsActive = updatedUser.IsActive;

            _repo.Update(existing);
        }

        public void Activate(int id)
        {
            var user = _repo.GetById(id);
            if (user == null) throw new Exception("User not found.");
            if (user.IsActive) throw new Exception("User is already active.");

            user.IsActive = true;
            _repo.Save();
        }

        public void Deactivate(int id)
        {
            var user = _repo.GetById(id);
            if (user == null) throw new Exception("User not found.");
            if (!user.IsActive) throw new Exception("User is already inactive.");

            user.IsActive = false;
            _repo.Save();
        }
    }
}

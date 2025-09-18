using DeptCorrespondenceSystem.Models;
using DeptCorrespondenceSystem.Repositories;

namespace DeptCorrespondenceSystem.Services
{
    public class UserService
    {
        private readonly UserRepository _repo;

        public UserService(UserRepository repo)
        {
            _repo = repo;
        }

       
        public void Add(User user)
        {
            user.CreatedOn = DateTime.UtcNow;

            // check duplicate email
            if (_repo.GetAll().Any(u => u.Email == user.Email))
                throw new Exception("Email already exists.");

            // check duplicate phone
            if (_repo.GetAll().Any(u => u.Phone == user.Phone))
                throw new Exception("Phone already exists.");

            _repo.Add(user);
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
            if (user == null)
                throw new Exception($"User with ID {id} not found.");
            return user;
        }

        public List<User> GetByRole(string role)
        {
            var users = _repo.GetByRole(role);
            if (users == null || users.Count == 0)
                throw new Exception($"No users found with role '{role}'.");
            return users;
        }

        public void Update(int id, User updatedUser)
        {
            var existing = _repo.GetById(id);
            if (existing == null)
                throw new Exception($"User with ID {id} not found.");

            // ✅ Check email uniqueness
            if (_repo.GetAll().Any(u => u.Email == updatedUser.Email && u.UserId != id))
                throw new Exception("Email already exists.");

            // ✅ Check phone uniqueness
            if (_repo.GetAll().Any(u => u.Phone == updatedUser.Phone && u.UserId != id))
                throw new Exception("Phone already exists.");

            // ✅ Update fields
            existing.Name = updatedUser.Name;
            existing.Email = updatedUser.Email;
            existing.Phone = updatedUser.Phone;
            existing.Role = updatedUser.Role;
            existing.IsActive = updatedUser.IsActive;

            _repo.Update(existing);
        }

        public void SetActiveStatus(int id, bool isActive)
        {
            var user = _repo.GetById(id);
            if (user == null)
                throw new Exception($"User with ID {id} not found.");

            if (isActive && user.IsActive)
                throw new Exception("User is already active.");

            if (!isActive && !user.IsActive)
                throw new Exception("User is already inactive.");

            user.IsActive = isActive;
            _repo.Update(user);
        }
        public void UpdateProfile(int id, string? phone, string? password)
        {
            var user = _repo.GetById(id);
            if (user == null) throw new Exception("User not found");

            if (!string.IsNullOrEmpty(phone))
                user.Phone = phone;

            if (!string.IsNullOrEmpty(password))
                user.PasswordHash = password; // later hash this

            _repo.UpdateProfile(user);
        }
        public void UpdateProfile(int id, string email, string phone, string? passwordHash)
        {
            _repo.UpdateProfile(id, email, phone, passwordHash);
        }
    }
}

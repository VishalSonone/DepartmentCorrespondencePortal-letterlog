using Microsoft.AspNetCore.Mvc;
using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.Models;
using DeptCorrespondenceSystem.Repositories;
using DeptCorrespondenceSystem.Services;
using DeptCorrespondenceSystem.DTOs;

namespace DeptCorrespondenceSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _service;

        public UsersController(AppDbContext context)
        {
            var repo = new UserRepository(context);
            _service = new UserService(repo);
        }

        // ✅ POST: api/users
        [HttpPost]
        public IActionResult CreateUser(UserDto dto)
        {
            try
            {
                var user = new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Role = dto.Role,
                    IsActive = dto.IsActive,
                    CreatedOn = DateTime.UtcNow,
                    PasswordHash = string.IsNullOrEmpty(dto.Password) ? "default123" : dto.Password
                };

                _service.Add(user);

                // hide password in response
                dto.UserId = user.UserId;
                dto.Password = null;

                return CreatedAtAction(nameof(CreateUser), new { id = user.UserId }, dto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // ✅ GET: api/users
        [HttpGet]
        public IActionResult GetUsers()
        {
            try
            {
                var users = _service.GetAll();
                var result = users.Select(u => new UserDto
                {
                    UserId = u.UserId,
                    Name = u.Name,
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    Password = null
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // ✅ GET: api/users/5
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            try
            {
                var user = _service.GetById(id);

                var result = new UserDto
                {
                    UserId = user.UserId,
                    Name = user.Name,
                    Email = user.Email,
                    Phone = user.Phone,
                    Role = user.Role,
                    IsActive = user.IsActive,
                    Password = null
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // ✅ GET: api/users/staff
        [HttpGet("staff")]
        public IActionResult GetStaff()
        {
            try
            {
                var users = _service.GetByRole("Staff");
                var result = users.Select(u => new UserDto
                {
                    UserId = u.UserId,
                    Name = u.Name,
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    Password = null
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // ✅ GET: api/users/clerk
        [HttpGet("clerk")]
        public IActionResult GetClerk()
        {
            try
            {
                var users = _service.GetByRole("Clerk");
                var result = users.Select(u => new UserDto
                {
                    UserId = u.UserId,
                    Name = u.Name,
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    Password = null
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // ✅ GET: api/users/admin
        [HttpGet("admin")]
        public IActionResult GetAdmin()
        {
            try
            {
                var users = _service.GetByRole("Admin");
                var result = users.Select(u => new UserDto
                {
                    UserId = u.UserId,
                    Name = u.Name,
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    Password = null
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        // ✅ PUT: api/users/5
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, UserDto dto)
        {
            try
            {
                var user = new User
                {
                    UserId = id,
                    Name = dto.Name,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Role = dto.Role,
                    IsActive = dto.IsActive
                };

                _service.Update(id, user);

                // return updated DTO (hide password)
                dto.UserId = id;
                dto.Password = null;

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        // ✅ PUT: api/users/5/activate
        [HttpPut("{id}/activate")]
        public IActionResult ActivateUser(int id)
        {
            try
            {
                _service.SetActiveStatus(id, true);
                return Ok(new { message = "User activated successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ✅ PUT: api/users/5/deactivate
        [HttpPut("{id}/deactivate")]
        public IActionResult DeactivateUser(int id)
        {
            try
            {
                _service.SetActiveStatus(id, false);
                return Ok(new { message = "User deactivated successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
       

        [HttpPatch("{id}/profile")]
        public IActionResult UpdateProfile(int id, [FromBody] UpdateProfileDto dto)
        {
            try
            {
                _service.UpdateProfile(id, dto.Email, dto.Phone, dto.PasswordHash);
                return Ok(new { message = "Profile updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}

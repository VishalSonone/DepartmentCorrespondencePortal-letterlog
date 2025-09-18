using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.Models;
using DeptCorrespondenceSystem.Repositories;
using DeptCorrespondenceSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeptCorrespondenceSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] // ✅ Only Admin can access
    public class AdminController : ControllerBase
    {
        private readonly AdminService _service;

        public AdminController(AppDbContext context)
        {
            var repo = new AdminRepository(context);
            _service = new AdminService(repo);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try { return Ok(_service.GetAll()); }
            catch (Exception ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try { return Ok(_service.GetById(id)); }
            catch (Exception ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("role/{role}")]
        public IActionResult GetByRole(string role)
        {
            try { return Ok(_service.GetByRole(role)); }
            catch (Exception ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpPost]
        public IActionResult Add(User user)
        {
            try
            {
                _service.Add(user);
                return Ok(new { message = "User added successfully." });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, User updatedUser)
        {
            try
            {
                _service.Update(id, updatedUser);
                return Ok(new { message = "User updated successfully." });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("activate/{id}")]
        public IActionResult Activate(int id)
        {
            try
            {
                _service.Activate(id);
                return Ok(new { message = "User activated successfully." });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("deactivate/{id}")]
        public IActionResult Deactivate(int id)
        {
            try
            {
                _service.Deactivate(id);
                return Ok(new { message = "User deactivated successfully." });
            }
            catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}

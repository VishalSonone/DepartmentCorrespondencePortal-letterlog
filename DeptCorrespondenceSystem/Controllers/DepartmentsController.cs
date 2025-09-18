using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.Repositories;
using DeptCorrespondenceSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeptCorrespondenceSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly DepartmentService _service;

        public DepartmentsController(AppDbContext context)
        {
            var repo = new DepartmentRepository(context);
            _service = new DepartmentService(repo);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_service.GetAll());
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                return Ok(_service.GetById(id));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}

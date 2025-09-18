using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DeptCorrespondenceSystem.Repositories
{
    public class DepartmentRepository
    {
        private readonly AppDbContext _context;

        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Department> GetAll()
        {
            return _context.Departments.Where(d => d.IsActive).ToList();
        }

        public Department? GetById(int id)
        {
            return _context.Departments.FirstOrDefault(d => d.DepartmentId == id);
        }
    }
}

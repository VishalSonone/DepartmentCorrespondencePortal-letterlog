using DeptCorrespondenceSystem.Models;
using DeptCorrespondenceSystem.Repositories;

namespace DeptCorrespondenceSystem.Services
{
    public class DepartmentService
    {
        private readonly DepartmentRepository _repo;

        public DepartmentService(DepartmentRepository repo)
        {
            _repo = repo;
        }

        public List<Department> GetAll()
        {
            var depts = _repo.GetAll();
            if (depts == null || depts.Count == 0)
                throw new Exception("No departments found.");
            return depts;
        }

        public Department GetById(int id)
        {
            var dept = _repo.GetById(id);
            if (dept == null)
                throw new Exception($"Department with ID {id} not found.");
            return dept;
        }
    }
}

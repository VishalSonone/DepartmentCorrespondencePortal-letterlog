using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.Models;
using Microsoft.EntityFrameworkCore;


namespace DeptCorrespondenceSystem.Repositories
{
    public class InwardLetterRepository
    {
        private readonly AppDbContext _context;

        public InwardLetterRepository(AppDbContext context)
        {
            _context = context;
        }


        public List<InwardLetter> GetAll()
        {
            return _context.InwardLetters
                .Include(l => l.FromDepartment)
                .Include(l => l.Clerk)
                .Include(l => l.Staff)
                .ToList();
        }

        public InwardLetter? GetById(int id)
        {
            return _context.InwardLetters
                .Include(l => l.FromDepartment)
                .Include(l => l.Clerk)
                .Include(l => l.Staff)
                .FirstOrDefault(l => l.InwardId == id);
        }

        public List<InwardLetter> GetByStaff(int staffId)
        {
            return _context.InwardLetters
                .Include(l => l.FromDepartment)
                .Include(l => l.Clerk)
                .Include(l => l.Staff)
                .Where(l => l.AssignedTo == staffId)
                .ToList();
        }

        public void Add(InwardLetter letter)
        {
            try
            {
                _context.InwardLetters.Add(letter);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }
        }
        public void Update(InwardLetter letter)
        {
            try
            {
                _context.InwardLetters.Update(letter);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }
        }




    }
}

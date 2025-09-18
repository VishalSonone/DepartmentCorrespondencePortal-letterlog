using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DeptCorrespondenceSystem.Repositories
{
    public class OutwardLetterRepository
    {
        private readonly AppDbContext _context;

        public OutwardLetterRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<OutwardLetter> GetAll()
        {
            return _context.OutwardLetters
                .Include(l => l.ToDepartment)
                .Include(l => l.Clerk)
                .Include(l => l.Staff)
                .ToList();
        }

        public OutwardLetter? GetById(int id)
        {
            return _context.OutwardLetters
                .Include(l => l.ToDepartment)
                .Include(l => l.Clerk)
                .Include(l => l.Staff)
                .FirstOrDefault(l => l.OutwardId == id);
        }

        public List<OutwardLetter> GetByStaff(int staffId)
        {
            return _context.OutwardLetters
                .Include(l => l.ToDepartment)
                .Include(l => l.Clerk)
                .Include(l => l.Staff)
                .Where(l => l.SenderStaff == staffId)
                .ToList();
        }

        public void Add(OutwardLetter letter)
        {
            _context.OutwardLetters.Add(letter);
            _context.SaveChanges();
        }

        public void Update(OutwardLetter letter)
        {
            _context.OutwardLetters.Update(letter);
            _context.SaveChanges();
        }
    }
}

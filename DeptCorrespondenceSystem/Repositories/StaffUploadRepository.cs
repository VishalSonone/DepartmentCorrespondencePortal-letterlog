using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.Models;

namespace DeptCorrespondenceSystem.Repositories
{
    public class StaffUploadRepository
    {
        private readonly AppDbContext _context;

        public StaffUploadRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<StaffUpload> GetAll() => _context.StaffUploads.ToList();

        public StaffUpload? GetById(int id) => _context.StaffUploads.Find(id);

        public StaffUpload? GetByLetter(string letterType, int letterId, int userId) =>
            _context.StaffUploads.FirstOrDefault(u => u.LetterType == letterType && u.LetterId == letterId && u.UploadedBy == userId);

        public void Add(StaffUpload upload)
        {
            _context.StaffUploads.Add(upload);
            _context.SaveChanges();
        }

        public void Update(StaffUpload upload)
        {
            _context.StaffUploads.Update(upload);
            _context.SaveChanges();
        }
    }
}

using DeptCorrespondenceSystem.Models;
using DeptCorrespondenceSystem.Repositories;

namespace DeptCorrespondenceSystem.Services
{
    public class StaffUploadService
    {
        private readonly StaffUploadRepository _repo;

        public StaffUploadService(StaffUploadRepository repo)
        {
            _repo = repo;
        }

        public List<StaffUpload> GetAll() => _repo.GetAll();

        public StaffUpload? GetById(int id) => _repo.GetById(id);

        public StaffUpload? GetByLetter(string letterType, int letterId, int userId) =>
            _repo.GetByLetter(letterType, letterId, userId);

        public void UploadOrReplace(StaffUpload upload)
        {
            var existing = _repo.GetByLetter(upload.LetterType, upload.LetterId, upload.UploadedBy);
            if (existing != null)
            {
                // Replace old record
                existing.FileUrl = upload.FileUrl;
                existing.UploadedOn = DateTime.UtcNow;
                _repo.Update(existing);
            }
            else
            {
                upload.UploadedOn = DateTime.UtcNow;
                _repo.Add(upload);
            }
        }
    }
}

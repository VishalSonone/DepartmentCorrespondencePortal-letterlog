using DeptCorrespondenceSystem.Models;
using DeptCorrespondenceSystem.Repositories;

namespace DeptCorrespondenceSystem.Services
{
    public class OutwardLetterService
    {
        private readonly OutwardLetterRepository _repo;
        private readonly LetterSequenceRepository _seqRepo;

        public OutwardLetterService(OutwardLetterRepository repo, LetterSequenceRepository seqRepo)
        {
            _repo = repo;
            _seqRepo = seqRepo;
        }

        public List<OutwardLetter> GetAll()
        {
            var letters = _repo.GetAll();
            if (letters.Count == 0) throw new Exception("No outward letters found.");
            return letters;
        }

        public OutwardLetter GetById(int id)
        {
            var letter = _repo.GetById(id);
            if (letter == null) throw new Exception($"Outward letter {id} not found.");
            return letter;
        }

        public List<OutwardLetter> GetByStaff(int staffId)
        {
            var letters = _repo.GetByStaff(staffId);
            if (letters.Count == 0) throw new Exception($"No outward letters for staff {staffId}.");
            return letters;
        }

        public void Add(OutwardLetter letter)
        {
            // system values
            letter.SentDate = DateTime.UtcNow;

            string today = DateTime.UtcNow.ToString("ddMMyyyy");
            int seq = _seqRepo.GetNextNumber(DateTime.UtcNow, "Outward");

            letter.SystemGeneratedNo = $"OUT-{today}-{seq:D3}";

            _repo.Add(letter);
        }

        public void PatchUpdate(int id, OutwardLetter updated)
        {
            var existing = _repo.GetById(id);
            if (existing == null) throw new Exception($"Outward letter {id} not found.");

            if (!string.IsNullOrEmpty(updated.LetterNo)) existing.LetterNo = updated.LetterNo;
            if (!string.IsNullOrEmpty(updated.Subject)) existing.Subject = updated.Subject;
            if (updated.ToDeptId.HasValue) existing.ToDeptId = updated.ToDeptId;
            if (!string.IsNullOrEmpty(updated.ToName)) existing.ToName = updated.ToName;
            if (!string.IsNullOrEmpty(updated.RefText)) existing.RefText = updated.RefText;
            if (!string.IsNullOrEmpty(updated.Mode)) existing.Mode = updated.Mode;
            if (updated.SenderStaff.HasValue) existing.SenderStaff = updated.SenderStaff;

            // ❌ Don’t touch SystemGeneratedNo, SentDate, CreatedBy
            _repo.Update(existing);
        }
    }
}

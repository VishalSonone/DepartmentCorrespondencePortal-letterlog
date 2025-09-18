using DeptCorrespondenceSystem.Repositories;

namespace DeptCorrespondenceSystem.Services
{
    public class LetterSequenceService
    {
        private readonly LetterSequenceRepository _repo;

        public LetterSequenceService(LetterSequenceRepository repo)
        {
            _repo = repo;
        }

        public int GetNextNumber(DateTime date, string type)
        {
            return _repo.GetNextNumber(date, type);
        }
    }
}

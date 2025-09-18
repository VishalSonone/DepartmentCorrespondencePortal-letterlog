using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.Models;

namespace DeptCorrespondenceSystem.Repositories
{
    public class LetterSequenceRepository
    {
        private readonly AppDbContext _context;

        public LetterSequenceRepository(AppDbContext context)
        {
            _context = context;
        }

        public int GetNextNumber(DateTime date, string type)
        {
            int year = date.Year;
            int month = date.Month;
            int day = date.Day;

            var seq = _context.LetterSequences
                .FirstOrDefault(s => s.Year == year && s.Month == month && s.Day == day && s.Type == type);

            if (seq == null)
            {
                seq = new LetterSequence
                {
                    Year = year,
                    Month = month,
                    Day = day,
                    Type = type,
                    LastNumber = 1
                };
                _context.LetterSequences.Add(seq);
            }
            else
            {
                seq.LastNumber += 1;
                _context.LetterSequences.Update(seq);
            }

            _context.SaveChanges();
            return seq.LastNumber;
        }
    }
}

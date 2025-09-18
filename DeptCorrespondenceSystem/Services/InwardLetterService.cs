using DeptCorrespondenceSystem.Models;
using DeptCorrespondenceSystem.Repositories;

namespace DeptCorrespondenceSystem.Services
{
    public class InwardLetterService
    {
        private readonly InwardLetterRepository _repo;
        private readonly LetterSequenceRepository _sequenceRepo;
        private readonly UserRepository _userRepo;
        private readonly IEmailService _emailService;

        public InwardLetterService(
            InwardLetterRepository repo,
            LetterSequenceRepository sequenceRepo,
            UserRepository userRepo,
            IEmailService emailService)
        {
            _repo = repo;
            _sequenceRepo = sequenceRepo;
            _userRepo = userRepo;
            _emailService = emailService;
        }

        // ----------------- GETTERS -----------------
        public List<InwardLetter> GetAll()
        {
            var letters = _repo.GetAll();
            if (letters == null || letters.Count == 0)
                throw new Exception("No inward letters found.");
            return letters;
        }

        public InwardLetter GetById(int id)
        {
            var letter = _repo.GetById(id);
            if (letter == null)
                throw new Exception($"Inward letter with ID {id} not found.");
            return letter;
        }

        public List<InwardLetter> GetByStaff(int staffId)
        {
            var letters = _repo.GetByStaff(staffId);
            if (letters == null || letters.Count == 0)
                throw new Exception($"No inward letters found for staff ID {staffId}.");
            return letters;
        }

        // ----------------- CREATE -----------------
        public void Add(InwardLetter letter)
        {
            // system date
            letter.ReceivedDate = DateTime.UtcNow;

            // generate system inward no
            string today = DateTime.UtcNow.ToString("ddMMyyyy");
            int seq = _sequenceRepo.GetNextNumber(DateTime.UtcNow, "Inward");
            letter.SystemGeneratedNo = $"INW-{today}-{seq:D3}";

            _repo.Add(letter);

            // ✅ Send email automatically if assigned
            if (letter.AssignedTo > 0)
            {
                if (letter == null || !letter.AssignedTo.HasValue || letter.AssignedTo.Value <= 0)
                    throw new Exception("Letter not found or not assigned.");

                var staff = _userRepo.GetById(letter.AssignedTo.Value);
                if (staff != null)
                {
                    SendReminderEmail(staff, letter);
                }

                if (staff != null)
                {
                    SendNewLetterEmail(staff, letter);
                }
            }
        }

        // ----------------- UPDATE -----------------
        public void Update(InwardLetter letter)
        {
            if (letter == null)
                throw new Exception("Invalid letter data.");
            _repo.Update(letter);
        }

        // ----------------- EMAIL ACTIONS -----------------
        public void ResendReminder(int id)
        {
            var letter = _repo.GetById(id);
            if (letter == null || letter.AssignedTo <= 0)
                throw new Exception("Letter not found or not assigned.");

            if (letter == null || !letter.AssignedTo.HasValue || letter.AssignedTo.Value <= 0)
                throw new Exception("Letter not found or not assigned.");

            var staff = _userRepo.GetById(letter.AssignedTo.Value);
            if (staff != null)
            {
                SendReminderEmail(staff, letter);
            }
            if (staff != null)
            {
                SendReminderEmail(staff, letter);
            }
        }

        // ----------------- PRIVATE HELPERS -----------------
        private void SendNewLetterEmail(User staff, InwardLetter letter)
        {
            string subject = $"New Inward Letter Assigned: {letter.SystemGeneratedNo}";
            string body = $@"
Hello {staff.Name},

You have been assigned a new inward letter.

📌 Letter No: {letter.SystemGeneratedNo}
📄 Subject: {letter.Subject}
🏢 From Department: {letter.FromDepartment?.DepartmentName ?? "N/A"}
📅 Date: {letter.ReceivedDate.ToShortDateString()}

Please log in to the system for more details.

Thanks,
Dept Correspondence System
";
            _emailService.SendEmailAsync(staff.Email, subject, body);
        }

        private void SendReminderEmail(User staff, InwardLetter letter)
        {
            string subject = $"Reminder: Inward Letter {letter.SystemGeneratedNo}";
            string body = $@"
Hello {staff.Name},

This is a reminder for the inward letter assigned to you.

📌 Letter No: {letter.SystemGeneratedNo}
📄 Subject: {letter.Subject}

Please take the required action.

Thanks,
Dept Correspondence System
";
            _emailService.SendEmailAsync(staff.Email, subject, body);
        }
    }
}

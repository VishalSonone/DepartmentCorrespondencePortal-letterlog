using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.DTOs;
using DeptCorrespondenceSystem.Models;
using DeptCorrespondenceSystem.Repositories;
using DeptCorrespondenceSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeptCorrespondenceSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InwardLettersController : ControllerBase
    {
        private readonly InwardLetterService _service;

        // 🔑 Constructor now injects EmailService too
        public InwardLettersController(AppDbContext context, IEmailService emailService)
        {
            var repo = new InwardLetterRepository(context);
            var seqRepo = new LetterSequenceRepository(context);
            var userRepo = new UserRepository(context); // 👈 add this

            // pass repo, seqRepo, userRepo, and email service
            _service = new InwardLetterService(repo, seqRepo, userRepo, emailService);
        }

        // ✅ GET: api/inwardletters
        [HttpGet]
        [Authorize(Roles = "Clerk,Admin")]
        public IActionResult GetAll()
        {
            try
            {
                var letters = _service.GetAll();
                return Ok(letters);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // ✅ GET: api/inwardletters/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Clerk,Admin")]
        public IActionResult GetById(int id)
        {
            try
            {
                var letter = _service.GetById(id);
                return Ok(letter);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // ✅ GET: api/inwardletters/staff/3
        [HttpGet("staff/{staffId}")]
        [Authorize(Roles = "Staff")]
        public IActionResult GetByStaff(int staffId)
        {
            try
            {
                var letters = _service.GetByStaff(staffId);
                return Ok(letters);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // ✅ POST: api/inwardletters
        [HttpPost]
        [Authorize(Roles = "Clerk")]
        public IActionResult AddInwardLetter(InwardLetterInput input)
        {
            try
            {
                var letter = new InwardLetter
                {
                    LetterNo = input.LetterNo,
                    Subject = input.Subject,
                    FromDeptId = input.FromDeptId,
                    FromName = input.FromName,
                    FromAddress = input.FromAddress,
                    Priority = input.Priority,
                    RefText = input.RefText,
                    Mode = input.Mode,
                    CreatedBy = input.CreatedBy,
                    AssignedTo = input.AssignedTo
                };

                // ✅ Service handles add + sending first email
                _service.Add(letter);

                return Ok(new
                {
                    message = "Inward letter added successfully",
                    letter.InwardId,
                    letter.LetterNo,
                    letter.SystemGeneratedNo,
                    letter.ReceivedDate
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ✅ PATCH: api/inwardletters/5
        [HttpPatch("{id}")]
        [Authorize(Roles = "Clerk")]
        public IActionResult UpdateInwardLetter(int id, [FromBody] InwardLetterUpdateInput input)
        {
            try
            {
                var letter = _service.GetById(id);
                if (letter == null) return NotFound(new { message = "Letter not found" });

                // update only allowed fields
                letter.LetterNo = input.LetterNo;
                letter.Subject = input.Subject;
                letter.FromDeptId = input.FromDeptId;
                letter.FromName = input.FromName;
                letter.FromAddress = input.FromAddress;
                letter.Priority = input.Priority;
                letter.RefText = input.RefText;
                letter.Mode = input.Mode;
                letter.AssignedTo = input.AssignedTo;

                _service.Update(letter);

                return Ok(new { message = "Inward letter updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ✅ PATCH: api/inwardletters/{id}/resend
        [HttpPatch("{id}/resend")]
        [Authorize(Roles = "Clerk")]
        public IActionResult ResendReminder(int id)
        {
            try
            {
                _service.ResendReminder(id);
                return Ok(new { message = "Reminder email sent successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

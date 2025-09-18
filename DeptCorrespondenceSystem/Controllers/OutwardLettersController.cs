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
    public class OutwardLettersController : ControllerBase
    {
        private readonly OutwardLetterService _service;

        public OutwardLettersController(AppDbContext context)
        {
            var repo = new OutwardLetterRepository(context);
            var seqRepo = new LetterSequenceRepository(context);
            _service = new OutwardLetterService(repo, seqRepo);
        }

        [HttpGet]
        [Authorize(Roles = "Clerk,Admin")]

        public IActionResult GetAll()
        {
            try { return Ok(_service.GetAll()); }
            catch (Exception ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Clerk,Admin")]

        public IActionResult GetById(int id)
        {
            try { return Ok(_service.GetById(id)); }
            catch (Exception ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("staff/{staffId}")]
        public IActionResult GetByStaff(int staffId)
        {
            try { return Ok(_service.GetByStaff(staffId)); }
            catch (Exception ex) { return NotFound(new { message = ex.Message }); }
        }
        [HttpPost]
        [Authorize(Roles = "Clerk")]

        public IActionResult Add(OutwardLetterInput input)
        {
            try
            {
                var letter = new OutwardLetter
                {
                    LetterNo = input.LetterNo,
                    Subject = input.Subject,
                    ToDeptId = input.ToDeptId,
                    ToName = input.ToName,
                    RefText = input.RefText,
                    Mode = input.Mode,
                    CreatedBy = input.CreatedBy,
                    SenderStaff = input.SenderStaff
                };

                _service.Add(letter);

                return Ok(new
                {
                    message = "Outward letter added.",
                    letter.OutwardId,
                    letter.SystemGeneratedNo,
                    letter.SentDate
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}")]
        [Authorize(Roles = "Clerk")]

        public IActionResult PatchUpdate(int id, OutwardLetterInput input)
        {
            try
            {
                var letter = new OutwardLetter
                {
                    LetterNo = input.LetterNo,
                    Subject = input.Subject,
                    ToDeptId = input.ToDeptId,
                    ToName = input.ToName,
                    RefText = input.RefText,
                    Mode = input.Mode,
                    SenderStaff = input.SenderStaff
                };

                _service.PatchUpdate(id, letter);
                return Ok(new { message = "Outward letter updated successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}

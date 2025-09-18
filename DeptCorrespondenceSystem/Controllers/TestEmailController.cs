using DeptCorrespondenceSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeptCorrespondenceSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestEmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public TestEmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        // GET: api/testemail/send
        [HttpGet("send")]
        public async Task<IActionResult> SendTestEmail(string to)
        {
            try
            {
                string subject = "✅ Test Email from Dept Correspondence System";
                string body = "Hello, this is a test email sent via Zoho SMTP integration.";

                await _emailService.SendEmailAsync(to, subject, body);

                return Ok(new { message = "Test email sent successfully!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

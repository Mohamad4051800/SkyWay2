using Microsoft.AspNetCore.Mvc;
using Skyway2.Services;

namespace Skyway2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmailTestController(IEmailService emailService) : ControllerBase
{
    [HttpPost("welcome")]
    public async Task<IActionResult> SendWelcomeEmail(string email)
    {
        await emailService.SendWelcomeEmail(email);

        return Ok("Welcome email sent successfully.");
    }
}
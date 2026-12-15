using Microsoft.AspNetCore.Mvc;

namespace NordicSolutions.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Application = "Nordic Solutions API",
            Status = "Healthy"
        });
    }
}
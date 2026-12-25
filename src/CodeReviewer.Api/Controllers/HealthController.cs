using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeReviewer.Api.Controllers
{
    [Route("health")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        public IActionResult Get()
        {
            return Ok(new { status = "Health is okay" });
        }
    }
}

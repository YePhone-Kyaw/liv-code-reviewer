using Microsoft.AspNetCore.Mvc;

namespace CodeReviewer.Api.Controllers
{
    [Route("webhooks")]
    [ApiController]
    public class WebhooksController : ControllerBase
    {
        private readonly ILogger<WebhooksController> _logger;

        public WebhooksController(ILogger<WebhooksController> logger)
        {
            _logger = logger;
        }

        [HttpPost("github")]
        public async Task<IActionResult> ReceiveGitHubWebhook([FromHeader(Name = "X-GitHub-Event")] string githubEvent)
        {
            var reader = new StreamReader(Request.Body);
            string body = await reader.ReadToEndAsync();

            _logger.LogInformation("Received {Event} with {Length} characters", githubEvent, body.Length);

            return Ok();
        }
    }
}

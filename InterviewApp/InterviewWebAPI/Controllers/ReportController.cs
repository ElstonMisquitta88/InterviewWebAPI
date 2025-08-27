using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InterviewWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        // ✅ Method Injection
        [HttpGet("generate")]
        public IActionResult GenerateReport([FromServices] IMessageService messageService)
        {
            messageService.Send("Report generated");
            return Ok("Report ready");
        }
    }
}

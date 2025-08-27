using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InterviewWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly IMessageService _messageService;

        // ✅ Constructor Injection
        public NotificationController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet("notify")]
        public IActionResult Notify()
        {
            _messageService.Send("Hello World");
            return Ok("Hello Worl");
        }
    }
}

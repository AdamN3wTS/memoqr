using api.Helpers;
using api.Models.Dtos;
using api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace api.Controller
{
    [ApiController]
    [Route("api/user-agent")]
    public class UserAgentController : ControllerBase
    {
        private readonly IUserAgentService _userAgentService;
        
        public UserAgentController(IUserAgentService userAgentService)
        {
            _userAgentService = userAgentService;
        }
        [HttpPost("new")]
        public async Task<IActionResult> AddUserAgent(CancellationToken ct)
        {
            Console.WriteLine("UserAgent new");

            var res = await _userAgentService.CreateUserAgentAsync(null,ct);
            


            if (!res.Success)
            {
                return BadRequest(res);
            }
            return Ok(res);
        }
        [HttpGet("get/{eventId:guid}")]
        public async Task<IActionResult> GetUserAgentForEvent([FromQuery] string token, Guid eventId, CancellationToken ct)
        {
            Console.WriteLine("UserAgent get");
            
            var res = await _userAgentService.GetUserAgentByTokenAsync(token,eventId,ct);
            
            if (!res.Success)
            {
                return BadRequest(res);
            }
            return Ok(res);
        }

        
    }
}
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using api.Helpers;
using api.Models.Dtos;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace api.Controller
{
    [ApiController]
    [Route("api/event")]
    public class EventController : ControllerBase
    {
        private readonly IEventService _eventService;
        public EventController(IEventService eventService)
        {
            _eventService = eventService;
        }
        [Authorize]
        [HttpPost("new-event")]
        public async Task<IActionResult> CreateEvent(CreateEventDto dto,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                Console.WriteLine("Tutaj bład");
                return BadRequest();
            }
            var UserId = UserHelper.GetUserId(User);
            if (UserId == Guid.Empty)
            {
                Console.WriteLine("Tutaj bład");

                return BadRequest();
            }
            var serviceResult = await _eventService.CreateEventAsync(UserId,dto,ct);
            if (serviceResult.Success = false)
            {
                return BadRequest();
            }
            return Ok();
        }
        
    }
}
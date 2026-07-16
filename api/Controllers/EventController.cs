using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using api.Helpers;
using api.Models.Dtos;
using api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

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
            if (serviceResult.Success ==false)
            {
                return BadRequest(serviceResult);
            }
            return Ok(serviceResult);
        }
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("my")]
        public async Task<IActionResult> GetEventsForUser(CancellationToken ct)
        {
            var UserId = UserHelper.GetUserId(User);
            if (UserId == Guid.Empty)
            {
                Console.WriteLine("Tutaj bład");

                return BadRequest();
            }
            var serviceResult = await _eventService.GetEventsForUser(UserId,ct);
            if (serviceResult.Success == false)
            {
                return BadRequest(serviceResult);
            }
            return Ok(serviceResult);
        }
        [HttpGet("find/{EventId:Guid}")]
        public async Task<IActionResult> GetEvent(Guid EventId,CancellationToken ct)
        {
            
            var serviceResult = await _eventService.GetEventByIdAsync(EventId,ct);
            if (serviceResult.Success == false)
            {
                return NotFound(serviceResult);
            }
            return Ok(serviceResult);
        }
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("find-full/{EventId:Guid}")]
        public async Task<IActionResult> GetFullEvent(Guid EventId,CancellationToken ct)
        {
            var UserId = UserHelper.GetUserId(User);
            if (UserId == Guid.Empty)
            {
                Console.WriteLine("Tutaj bład");

                return BadRequest();
            }   
            var serviceResult = await _eventService.GetFullEventByIdAsync(EventId,UserId,ct);
            if (serviceResult.Success == false)
            {
                return NotFound(serviceResult);
            }
            return Ok(serviceResult);
        }
    }
}
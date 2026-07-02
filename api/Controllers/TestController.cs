using api.Helpers;
using api.Models.Dtos;
using api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace api.Controller
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        public TestController()
        {
        }
        [HttpGet("test")]
        public async Task<IActionResult> Test()
        {
            return Ok("Ok");
        }
        
    }
}
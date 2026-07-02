using api.Helpers;
using api.Models.Dtos;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace api.Controller
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService=authService;
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto,CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var ServiceResult = await _authService.LoginAsync(dto,ct);
                if (ServiceResult.Success == false || ServiceResult.Data == null)
                {
                    return BadRequest(ServiceResult);
                }
                Response.Cookies.Append("refreshToken",ServiceResult.Data.Plain!,new CookieOptions
                {
                   HttpOnly= true,
                   Secure=true,
                   SameSite=SameSiteMode.None,
                   Expires= ServiceResult.Data.ExpDatePlain 
                });
                var LoginControllerResponseDto = new LoginControllerResponseDto(ServiceResult.Data.Token);
                var ResponseDto = new ResponseDto<LoginControllerResponseDto>
                {
                    Data=LoginControllerResponseDto,
                    Success=true,
                    Message=ServiceResult.Message
                };
                return Ok(ResponseDto);
            }
            var response = ResponseHelper.GenerateResponse<object>(null,"Error login",false);
            return BadRequest(response);
        } 
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                var response = ResponseHelper.GenerateResponse<object>(null,"Error Register",false);
                return BadRequest(response);
            }
            
            var ServiceResult = await _authService.RegisterAsync(dto,ct);
            return Ok(ServiceResult);
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            var Token = Request.Cookies["refreshToken"];
            if (String.IsNullOrWhiteSpace(Token))
            {
                var badResponse = ResponseHelper.GenerateResponse<object>(null,"Error null Token",false);
                return BadRequest(badResponse);
            }
            var AuthService = await _authService.Logout(Token,ct);
            
            Response.Cookies.Delete("refreshToken", new CookieOptions{
                HttpOnly= true,
                Secure=true,
                SameSite=SameSiteMode.None, 
            });
            return AuthService.Success==true ? Ok(AuthService) : BadRequest(AuthService);
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(CancellationToken ct)
        {
            var Token = Request.Cookies["refreshToken"];
            if (String.IsNullOrWhiteSpace(Token))
            {
                var badResponse = ResponseHelper.GenerateResponse<object>(null,"Error null Token",false);
                return BadRequest(badResponse);
            }
            var ServiceResult = await _authService.RefreshTokenAsync(Token,ct);
            if (ServiceResult.Success == false){
                return BadRequest(ServiceResult);
            }
            Response.Cookies.Delete("refreshToken", new CookieOptions{
                HttpOnly= true,
                Secure=true,
                SameSite=SameSiteMode.None, 
            });
            Response.Cookies.Append("refreshToken",ServiceResult.Data.Plain!,new CookieOptions
            {
                HttpOnly= true,
                Secure=true,
                SameSite=SameSiteMode.None,
                Expires= ServiceResult.Data.ExpDatePlain 
            });
            var LoginControllerResponseDto = new LoginControllerResponseDto(ServiceResult.Data.Token);
            var ResponseDto = new ResponseDto<LoginControllerResponseDto>
            {
                Data=LoginControllerResponseDto,
                Success=true,
                Message=ServiceResult.Message
            };
            return Ok(ResponseDto);
            
        }
    }
}
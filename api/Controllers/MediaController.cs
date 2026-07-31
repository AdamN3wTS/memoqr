using System.Data;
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
    [Route("api/media")]
    public class MediaController : ControllerBase
    {
        private readonly IMediaService _mediaService;
        private readonly IMediaUploadService _mediaUploadService;
        public MediaController(IMediaService mediaService,IMediaUploadService mediaUploadService)
        {
            _mediaUploadService = mediaUploadService;
            _mediaService=mediaService;
        }
        [HttpPost("upload-media")]
        public async Task<IActionResult> UploadMedia([FromBody] GetUploadUrlDto dto, CancellationToken ct)
        {
            var mediaId = Guid.NewGuid(); 
            var url = await _mediaUploadService.GenerateUploadUrl(dto.EventId, mediaId, dto.ContentLength, dto.ContentType);
            if (url.Success == false)
            {
                return BadRequest(url);
            }
            return Ok(ResponseHelper.GenerateResponse<object>(new { uploadUrl = url.Data, mediaId },"success",true));
        }
        [HttpPost("upload-done")]
        public async Task<IActionResult> UploadDone([FromBody] UploadDoneDto dto,CancellationToken ct)
        {
            var res = await _mediaService.UploadDoneFile(dto);
            return Ok(res);
        }
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPatch("{MediaId:guid}/visibility")]
        public async Task<IActionResult> EditVisibility(Guid MediaId,CancellationToken ct)
        {
            
            var UserId = UserHelper.GetUserId(User);
            if (UserId == Guid.Empty)
            {
                Console.WriteLine("Tutaj bład");

                return BadRequest();
            }
            var res = await _mediaService.ChangeVisability(MediaId,UserId,ct);   
            return res.Success ? Ok(res) : BadRequest(res);
        }
        [HttpGet("medias/${EventId}:Guid")]
        public async Task<IActionResult> GetMediasForEvent(Guid EventId,CancellationToken ct)
        {
            return Ok();
        }

        
    }
}
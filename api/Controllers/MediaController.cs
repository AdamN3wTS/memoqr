using api.Helpers;
using api.Models.Dtos;
using api.Services;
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
            var url = _mediaUploadService.GenerateUploadUrl(dto.EventId, mediaId, dto.ContentLength, dto.ContentType);
            return Ok(new { uploadUrl = url, mediaId });
        }
        [HttpPost("upload-done")]
        public async Task<IActionResult> UploadDone([FromBody] UploadDoneDto dto,CancellationToken ct)
        {
            var res = await _mediaService.UploadDoneFile(dto);
            return Ok(res);
        }
        // [HttpGet("media-user")]

        
    }
}
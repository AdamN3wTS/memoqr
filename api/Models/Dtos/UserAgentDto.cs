namespace api.Models.Dtos
{
    public class UserAgentDto
    {
        public string? Name{ get; set; }
        public string VisitorToken { get; set; }
        public Guid VisitorId { get; set; }
        public List<MediaDto> Medias { get; set; }
    };
}
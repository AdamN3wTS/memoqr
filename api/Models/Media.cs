using api.Models.Enums;

namespace api.Models
{
    public class Media : BaseEntity
    {
        public Guid AddedBy {get;set;}
        public AddedByType AddedByType { get; set; } = AddedByType.User;
        public MediaType MediaType { get; set; } = MediaType.Image;
        public string? FileUrl { get; set; }
        public MediaStatus Status { get; set; } = MediaStatus.Processing;
        public required PartyEvent PartyEvent {get;set;}
        public required Guid PartyEventId {get;set;}


    }
}
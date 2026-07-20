using api.Models.Enums;

namespace api.Models
{
    public class PartyEvent : BaseEntity
    {
        public User User {get;set;}
        public Guid UserId {get;set;}
        public DateTime EndAt {get;set;} = DateTime.UtcNow.AddYears(1);
        public DateTime? StoppedAt {get;set;}
        public Guid PackageId {get;set;}
        public Package Package {get;set;}
        public string Name {get;set;}
        public string QrUrl {get;set;}
        public EventEnum Type {get;set;}
        public EventStatusEnum Status {get;set;}
        public List<Media> Medias {get;set;} = new List<Media>();
    }
}
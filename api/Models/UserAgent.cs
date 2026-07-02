using api.Models.Enums;

namespace api.Models
{
    public class UserAgent : BaseEntity
    {
        public Guid EventId {get;set;}
        public string VisitorToken {get;set;} = "";
        public EventEnum EventType {get;set;}
    }
}
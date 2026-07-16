using api.Models.Enums;

namespace api.Models
{
    public class UserAgent : BaseEntity
    {
        public string? Name {get;set;}
        public Guid EventId {get;set;}
        public string VisitorToken {get;set;} = "";
    }
}
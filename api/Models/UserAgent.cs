using api.Models.Enums;

namespace api.Models
{
    public class UserAgent : BaseEntity
    {
        public string? Name {get;set;}
        public string VisitorToken {get;set;} = "";
    }
}
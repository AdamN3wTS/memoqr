using api.Models.Enums;

namespace api.Models
{
    public class User : BaseEntity
    {
        public string Email {get;set;} = "";
        public string Name {get;set;} = "";
        public string? PasswordHash {get;set;}
        public string AvatarURL {get;set;} = "";
        public RoleEnum Role {get;set;}
        public bool EmailVerifed {get;set;} = false;
        public string? google_id {get;set;}

        public List<PartyEvent> PartyEvents {get;set;} = new List<PartyEvent>();
    
    }
}
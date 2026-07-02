namespace api.Models
{
    public class RefreshToken : BaseEntity
    {
        public Guid UserId {get;set;}
        public User User {get;set;}
        public required string Hash {get;set;}
        public DateTime ExpAt {get;set;}
        public DateTime? RevokedAt {get;set;}
        public string? RevokedReason {get;set;}
        public Guid? ParentId {get;set;}
        public RefreshToken? Parent {get;set;}
    }
}
using api.Models.Enums;

namespace api.Models
{
    public class Like : BaseEntity
    {
        public AddedByType AddedByType {get;set;}
        public Guid? AddedByUserId {get;set;}
        public User? User {get;set;}
        public Guid? AddedByUserAgentId {get;set;}
        public UserAgent? UserAgent {get;set;}

        public Guid? MediaId {get;set;}
        public Media? Media {get;set;}

        public Guid? CommentId {get;set;}
        public Comment? Comment {get;set;}
    }
}
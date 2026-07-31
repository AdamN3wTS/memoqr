using api.Models.Enums;

namespace api.Models
{
    public class Comment : BaseEntity
    {
        public AddedByType AddedByType {get;set;}
        public Guid? AddedByUserId {get;set;}
        public User? User {get;set;}
        public Guid? AddedByUserAgentId {get;set;}
        public UserAgent? UserAgent {get;set;}
        public string Message {get;set;}
        public Guid? MediaId {get;set;}
        public Media? Media {get;set;}
        public Guid? CommentId {get;set;}
        public Comment? CommentTarget {get;set;}
        public List<Comment> Comments {get;set;} = new();
        public List<Like> Likes {get;set;} = new();

        public int LikesCount { get; set; } = 0;
        public int CommentCount { get; set; } =0;
    }
}
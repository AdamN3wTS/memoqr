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
        public  PartyEvent PartyEvent {get;set;}
        public  Guid PartyEventId {get;set;}
        public bool IsVisible {get;set;} = true;
        public List<Comment> Comments {get;set;} = new();
        public List<Like> Likes {get;set;} = new();

        public int LikesCount { get; set; } = 0;
        public int CommentCount { get; set; } =0;


    }
}
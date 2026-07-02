
using api.Models.Enums;

namespace api.Models
{
    public class Purchase : BaseEntity
    {
        public User User {get;set;}
        public Guid UserId {get;set;}
        public Package Package {get;set;}
        public Guid PackageId {get;set;}
        public PartyEvent PartyEvent {get;set;}
        public Guid PartyEventId {get;set;}
        public decimal Price {get;set;}
        public PurchaseStatusEnum Status {get;set;}

    }
}
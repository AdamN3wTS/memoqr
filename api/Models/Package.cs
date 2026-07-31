
using api.Models.Enums;

namespace api.Models
{
    public class Package : BaseEntity
    {
        public decimal Price {get;set;}
        public PackageEnum Type {get;set;}
        public int Limit {get;set;} =0;
        public int MaxDays {get;set;}=0;
        public int EndAtDays {get;set;} =0;
        public int MaxViewDays {get;set;} =0;
        public bool IsVideoAccepted {get;set;} = false;
        public string Name {get;set;}
    }
}
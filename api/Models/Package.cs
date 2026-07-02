
using api.Models.Enums;

namespace api.Models
{
    public class Package : BaseEntity
    {
        public decimal Price {get;set;}
        public PackageEnum Type {get;set;}
        public int Limit {get;set;}
        public string Name {get;set;}
    }
}
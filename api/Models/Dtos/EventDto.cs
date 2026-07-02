using api.Models.Enums;

namespace api.Models.Dtos
{
    public record CreateEventDto(Guid PackageId,string Name,int type);
    

}
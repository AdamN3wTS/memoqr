namespace api.Models.Dtos
{
    public record UserMeDto(Guid UserId,string Name,string Avatar,string Email,List<Guid> Events);

}
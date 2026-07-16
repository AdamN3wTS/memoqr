namespace api.Models.Dtos
{
    public record PackageDto(Guid PackageId,string Name,decimal Price,int Limit);
}
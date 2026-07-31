using api.Models.Enums;

namespace api.Models.Dtos
{
    public record CreateEventDto(Guid PackageId,string Name,int Type);
    public record EventDto(
        Guid EventId,
        string Name,
        string QrUrl,
        Guid PackageId,
        EventEnum Type,
        EventStatusEnum Status,
        DateTime EndAt,
        DateTime? StoppedAt
    );
    public record FullEventDto(
        Guid EventId,
        string Name,
        string QrUrl,
        Guid PackageId,
        EventEnum Type,
        EventStatusEnum Status,
        DateTime EndAt,
        DateTime? StoppedAt,
        bool isPassowrd,
        List<MediaDto> Medias,
        int Limit,
        int MediasLength
        
    );
    public record SetEventPasswordDto(Guid EventId,string password);
    public record GetEventPasswordDto(Guid EventId,string password);


}
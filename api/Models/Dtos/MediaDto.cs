namespace api.Models.Dtos
{
    public record UploadFileBatch(Guid EventId);
    public record UploadFile(Guid Id,string Url);
    public record UploadDoneDto(Guid AddedById,string FileUrl);
    public record GetUploadUrlDto(
        Guid EventId,
        long ContentLength,
        string ContentType
    );
    public record MediaDto(
        Guid MediaId,
        string FileUrl
    );
}
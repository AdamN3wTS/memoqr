namespace api.Models.Dtos
{
    public record UploadFileBatch(Guid EventId);
    public record UploadFile(Guid Id,string Url);
    public record UploadDone(Guid Id,string FileUrl);
    public record GetUploadUrlDto(
        Guid EventId,
        long ContentLength,
        string ContentType
    );
}
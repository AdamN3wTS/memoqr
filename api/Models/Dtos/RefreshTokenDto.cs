namespace api.Models.Dtos
{
    public record RefreshTokenResponseDto(string message,bool success,Guid? UserId,string? plain,DateTime? exp);
    public record NewRefreshTokenResponseDto(string plain,DateTime exp);

    public record RevokeRefreshTokenDto(string message,bool success);

}
namespace api.Models.Dtos
{
    public record LoginDto(string NameOrEmail,string Password);
    public record LoginResponseDto(Guid UserId,string Plain,string Token,DateTime ExpDatePlain);
    public record RegisterDto(string Name,string Email,string Password);
    public record LoginControllerResponseDto(string Token);

}
using api.Models.Dtos;

namespace api.Helpers
{
    public static class ResponseHelper
    {
        public static ResponseDto<T?> GenerateResponse<T>(T? Data,string Message,bool Success,bool Error=false)
        {
            return new ResponseDto<T?>
            {
                Data=Data,
                Message=Message,
                Success=Success,
                Error=Error
            };
        }
    }
}
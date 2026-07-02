namespace api.Models.Dtos
{
    public class ResponseDto<T>
    {
        public T? Data {get;set;}
        public string? Message {get;set;}
        public bool Success {get;set;}
        public bool Error {get;set;} = false;
    }
}
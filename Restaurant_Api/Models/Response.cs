namespace Restaurant_Api.Models
{
    
    public class Response
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; } = "";
        public object Data { get; set; }
    }
}
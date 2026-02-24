namespace WebApp.Models
{
    public class ErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }

        public ErrorResponse(int statusCode, string message, string error)
        {
            StatusCode = statusCode;
            Message = message;
            Error = error;
        }
    }
}
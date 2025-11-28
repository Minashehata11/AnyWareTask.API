namespace AnyWareTask.API.Helpers
{
    public  class ApiCustomResponse<T>
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public bool success { get; set; }
        public T? Data { get; set; }
        public object? Errors { get; set; }

        public ApiCustomResponse(int statusCode, string? message, bool success, T? data)
        {
            StatusCode = statusCode;
            Message = message;
            this.success = success;
            Data = data;
        }
        public static ApiCustomResponse<T> SuccessResponse( T? data ,string? message=null)
        {
            return new ApiCustomResponse<T>(200, message, true, data);
        }
        public static ApiCustomResponse<T> FailResponse(string? message ,int statusCode=400, T? data = default, object? errors = null)
        {
            return new ApiCustomResponse<T>(statusCode, message, false, default) { Errors = errors }; 
        }
    }
}

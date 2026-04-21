namespace LibraryAPI.DTOs
{
    public class ApiResponse<T>
    {
        public string Status { get; set; } = "success";
        public string? Message { get; set; }
        public T? Data { get; set; }
        public int? Total { get; set; }
        public string? Error { get; set; }
    }
}
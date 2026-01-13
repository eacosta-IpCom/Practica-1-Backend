namespace TaskApi.Models
{
    public class GenericResponse<T>
    {
        public int Status { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Payload { get; set; }
    }
}

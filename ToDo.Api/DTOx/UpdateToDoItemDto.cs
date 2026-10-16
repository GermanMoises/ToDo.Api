namespace ToDo.Api.DTOx
{
    public class UpdateToDoItemDto
    {
        public string Name { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
    }
}

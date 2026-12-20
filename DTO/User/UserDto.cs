namespace DTO;

public class UserDto
{
    public int Id { get; set; }
    public string Mail { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
}

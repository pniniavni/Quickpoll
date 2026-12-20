namespace DTO;

public class CouponDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string FileToDownload { get; set; } = string.Empty;
}

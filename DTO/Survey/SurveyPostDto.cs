namespace DTO;

public class SurveyPostDto
{
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int CouponId { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
}

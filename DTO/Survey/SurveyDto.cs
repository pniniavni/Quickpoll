namespace DTO;

public class SurveyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int CouponId { get; set; }
    public string CouponDescription { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserMail { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}

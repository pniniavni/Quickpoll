namespace DTO;

public class CompanyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CompanyPostDto
{
    public string Name { get; set; } = string.Empty;
}

public class CouponDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string FileToDownload { get; set; } = string.Empty;
}

public class CouponPostDto
{
    public string Description { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string FileToDownload { get; set; } = string.Empty;
}

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CategoryPostDto
{
    public string Name { get; set; } = string.Empty;
}

public class UserDto
{
    public int Id { get; set; }
    public string Mail { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
}

public class UserPostDto
{
    public string Mail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int CompanyId { get; set; }
}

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

public class SurveyPostDto
{
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int CouponId { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
}

public class QuestionDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int SurveyId { get; set; }
}

public class QuestionPostDto
{
    public string Text { get; set; } = string.Empty;
    public int SurveyId { get; set; }
}

public class OptionDto
{
    public int Id { get; set; }
    public int AnswerNumber { get; set; }
    public string Text { get; set; } = string.Empty;
    public int QuestionId { get; set; }
}

public class OptionPostDto
{
    public int AnswerNumber { get; set; }
    public string Text { get; set; } = string.Empty;
    public int QuestionId { get; set; }
}

public class SurveyAnswerDto
{
    public int Id { get; set; }
    public int SurveyId { get; set; }
}

public class SurveyAnswerPostDto
{
    public int SurveyId { get; set; }
}

public class UserAnswerDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int OptionId { get; set; }
}

public class UserAnswerPostDto
{
    public int UserId { get; set; }
    public int OptionId { get; set; }
}
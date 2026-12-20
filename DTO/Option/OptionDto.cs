namespace DTO;

public class OptionDto
{
    public int Id { get; set; }
    public int AnswerNumber { get; set; }
    public string Text { get; set; } = string.Empty;
    public int QuestionId { get; set; }
}

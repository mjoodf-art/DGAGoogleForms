namespace GoogleForms.Core.DTOs;

public class ResponseDto
{
    public int Id { get; set; }
    public int FormId { get; set; }
    public string FormTitle { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
    public string? RespondentIdentifier { get; set; }
    public List<AnswerDto> Answers { get; set; } = new();
}

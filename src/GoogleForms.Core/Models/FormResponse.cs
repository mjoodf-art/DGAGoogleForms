namespace GoogleForms.Core.Models;

public class FormResponse
{
    public int Id { get; set; }
    public int FormId { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// JSON array of AnswerDto objects containing questions and answers.
    /// Classified answers are AES-256 encrypted before serialisation.
    /// </summary>
    public string AnswersJson { get; set; } = "[]";

    public string? RespondentIdentifier { get; set; }  // email/IP (optional)
    public string? IpAddress { get; set; }

    public Form Form { get; set; } = null!;
}

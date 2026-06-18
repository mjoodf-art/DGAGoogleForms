namespace GoogleForms.Core.DTOs;

public class OptionDto
{
    public int Id { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public string? OptionTextAR { get; set; }
    public int Order { get; set; }
}

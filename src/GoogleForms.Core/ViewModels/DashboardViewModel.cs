using GoogleForms.Core.DTOs;

namespace GoogleForms.Core.ViewModels;

public class DashboardViewModel
{
    public int TotalForms { get; set; }
    public int ActiveForms { get; set; }
    public int TotalResponses { get; set; }
    public int ThisMonthResponses { get; set; }
    public List<FormDto> RecentForms { get; set; } = new();
    public int CurrentUserId { get; set; }
    public string CurrentUsername { get; set; } = string.Empty;
}

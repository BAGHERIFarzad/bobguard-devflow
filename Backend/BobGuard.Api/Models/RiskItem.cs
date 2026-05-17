namespace BobGuard.Api.Models;

public class RiskItem
{
    public string Title { get; set; } = string.Empty;
    public string Severity { get; set; } = "Medium";
    public string Mitigation { get; set; } = string.Empty;
}
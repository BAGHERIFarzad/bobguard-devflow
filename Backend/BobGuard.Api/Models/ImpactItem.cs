namespace BobGuard.Api.Models;

public class ImpactItem
{
    public string Layer { get; set; } = string.Empty;
    public string FileOrModule { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium";
}
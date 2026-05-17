namespace BobGuard.Api.Models;

public class DevFlowRequest
{
    public string ProjectName { get; set; } = string.Empty;
    public string RequestType { get; set; } = string.Empty;
    public string TechStack { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Logs { get; set; } = string.Empty;
    public string RepositoryNotes { get; set; } = string.Empty;
}
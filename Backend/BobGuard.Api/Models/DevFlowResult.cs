namespace BobGuard.Api.Models;

public class DevFlowResult
{
    public string AnalysisType { get; set; } = string.Empty;
    public string ScenarioLabel { get; set; } = string.Empty;
    public int ConfidenceScore { get; set; }
    public string EstimatedTimeSaved { get; set; } = string.Empty;

    public string ExecutiveSummary { get; set; } = string.Empty;
    public List<ImpactItem> ImpactMap { get; set; } = new();
    public List<string> ImplementationPlan { get; set; } = new();
    public List<TestPlanItem> TestPlan { get; set; } = new();
    public List<RiskItem> Risks { get; set; } = new();

    public string PullRequestTitle { get; set; } = string.Empty;
    public string PullRequestSummary { get; set; } = string.Empty;

    public List<string> BobWorkflow { get; set; } = new();
    public List<string> RecommendedNextBobPrompts { get; set; } = new();
    public List<string> BobEvidenceChecklist { get; set; } = new();
}
using BobGuard.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace BobGuard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DevFlowController : ControllerBase
{
    [HttpPost("analyze")]
    [ProducesResponseType(typeof(DevFlowResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<DevFlowResult> Analyze([FromBody] DevFlowRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ProjectName))
        {
            return BadRequest("Project name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return BadRequest("Description is required.");
        }

        var normalizedType = NormalizeRequestType(request.RequestType);

        var result = normalizedType switch
        {
            "bug" => BuildBugResult(request),
            "feature" => BuildFeatureResult(request),
            "refactor" => BuildRefactorResult(request),
            "security" => BuildSecurityResult(request),
            "performance" => BuildPerformanceResult(request),
            _ => BuildGenericResult(request)
        };

        return Ok(result);
    }

    [HttpGet("metrics")]
    public ActionResult<object> GetMetrics()
    {
        return Ok(new
        {
            product = "BobGuard DevFlow",
            status = "Operational",
            supportedRequestTypes = new[]
            {
                "Bug",
                "Feature",
                "Refactor",
                "Security",
                "Performance"
            },
            generatedSections = new[]
            {
                "Executive Summary",
                "Repository Impact Map",
                "Implementation Plan",
                "Test Strategy",
                "Risk Radar",
                "Pull Request Pack",
                "IBM Bob Evidence"
            },
            bobEvidenceRequired = true,
            demoReady = true
        });
    }

    [HttpGet("templates/{type}")]
    public ActionResult<DevFlowRequest> GetTemplate(string type)
    {
        var normalizedType = NormalizeRequestType(type);

        var template = normalizedType switch
        {
            "bug" => new DevFlowRequest
            {
                ProjectName = "Customer Portal",
                RequestType = "Bug",
                TechStack = ".NET 10, React, TypeScript, SQL Server",
                Description = "The user profile avatar is uploaded successfully but disappears after refreshing the page.",
                Logs = "GET /api/auth/me returns user data without avatarUrl.",
                RepositoryNotes = "Frontend uses Profile.tsx. Backend uses AuthController and user profile endpoint."
            },
            "feature" => new DevFlowRequest
            {
                ProjectName = "DevFlow Platform",
                RequestType = "Feature",
                TechStack = ".NET 10, React, TypeScript",
                Description = "Add export buttons so users can download a Markdown report, JSON analysis, and copy a PR summary.",
                Logs = "",
                RepositoryNotes = "Frontend has result tabs. Backend returns structured DevFlowResult."
            },
            "security" => new DevFlowRequest
            {
                ProjectName = "Admin Dashboard",
                RequestType = "Security",
                TechStack = ".NET 10, React, JWT, SQL Server",
                Description = "Review authentication flow and identify risks around JWT storage, protected routes, and API authorization.",
                Logs = "401 Unauthorized on /api/auth/me after page refresh.",
                RepositoryNotes = "Frontend uses localStorage token. Backend uses JWT bearer authentication."
            },
            "performance" => new DevFlowRequest
            {
                ProjectName = "Analytics Dashboard",
                RequestType = "Performance",
                TechStack = ".NET 10, React, SQL Server",
                Description = "Dashboard loads slowly when fetching user statistics and chart data.",
                Logs = "GET /api/dashboard/stats takes 4.8 seconds.",
                RepositoryNotes = "Backend aggregates stats from multiple tables. Frontend renders charts after API response."
            },
            _ => new DevFlowRequest
            {
                ProjectName = "Architecture Cleanup",
                RequestType = "Refactor",
                TechStack = ".NET 10, React, TypeScript",
                Description = "Improve code organization and separate business logic from controllers.",
                Logs = "",
                RepositoryNotes = "Current controller contains business logic directly."
            }
        };

        return Ok(template);
    }

    private static string NormalizeRequestType(string requestType)
    {
        return string.IsNullOrWhiteSpace(requestType)
            ? "generic"
            : requestType.Trim().ToLowerInvariant();
    }

    private static DevFlowResult BuildBugResult(DevFlowRequest request)
    {
        return new DevFlowResult
        {
            AnalysisType = "Bug Diagnosis",
            ScenarioLabel = "Profile persistence bug",
            ConfidenceScore = 91,
            EstimatedTimeSaved = "2-4 hours saved",

            BobWorkflow = new List<string>
            {
                "Trace UI symptom to API contract",
                "Check persistence path",
                "Identify regression test points"
            },

            RecommendedNextBobPrompts = new List<string>
            {
                "Ask Bob to inspect Profile.tsx and AuthController.cs for avatarUrl mapping.",
                "Ask Bob to generate regression tests for profile refresh behavior."
            },

            ExecutiveSummary =
                $"BobGuard DevFlow analyzed a bug in '{request.ProjectName}'. " +
                $"The issue appears to involve a mismatch between the expected user-facing behavior and the data returned by the backend. " +
                $"For the stack ({request.TechStack}), the delivery plan focuses on reproducing the bug, tracing the API response, validating persistence, and adding regression tests.",

            ImpactMap = new List<ImpactItem>
            {
                new()
                {
                    Layer = "Frontend",
                    FileOrModule = "Profile.tsx / user state management",
                    Reason = "The UI depends on the latest profile payload after refresh and must correctly render persisted data.",
                    Priority = "High"
                },
                new()
                {
                    Layer = "Backend",
                    FileOrModule = "AuthController / profile endpoint",
                    Reason = "The API response must include the missing field required by the frontend.",
                    Priority = "High"
                },
                new()
                {
                    Layer = "Database",
                    FileOrModule = "Users table / profile persistence",
                    Reason = "The bug may be caused by a field not being saved or not being selected when loading the profile.",
                    Priority = "High"
                },
                new()
                {
                    Layer = "Quality",
                    FileOrModule = "Regression tests",
                    Reason = "A test must confirm that the value remains available after refresh or re-authentication.",
                    Priority = "Medium"
                }
            },

            ImplementationPlan = new List<string>
            {
                "Reproduce the bug with a clean browser session and capture the exact API response.",
                "Use IBM Bob to inspect the profile flow across frontend, controller, service, and persistence layers.",
                "Verify whether the missing field is saved correctly in the database.",
                "Update the backend response contract so the frontend receives the required profile data.",
                "Update the frontend state mapping only if the API already returns the correct field under another name.",
                "Add regression tests covering refresh/reload behavior.",
                "Prepare a PR summary with reproduction steps, fix explanation, and validation evidence."
            },

            TestPlan = new List<TestPlanItem>
            {
                new()
                {
                    Type = "Unit Test",
                    Scenario = "Map persisted profile data to the API response contract.",
                    ExpectedResult = "The response contains all fields required by the frontend, including the previously missing value."
                },
                new()
                {
                    Type = "Integration Test",
                    Scenario = "Upload/update the profile data and call the profile endpoint after reload.",
                    ExpectedResult = "The same value is returned consistently after refresh."
                },
                new()
                {
                    Type = "Manual Regression Test",
                    Scenario = "Perform the bug scenario from the UI and refresh the browser.",
                    ExpectedResult = "The profile data remains visible and no fallback/empty state appears."
                }
            },

            Risks = new List<RiskItem>
            {
                new()
                {
                    Title = "Contract mismatch",
                    Severity = "High",
                    Mitigation = "Document the API response shape and keep frontend/backend field names aligned."
                },
                new()
                {
                    Title = "Partial persistence fix",
                    Severity = "High",
                    Mitigation = "Validate both write and read paths instead of only patching the UI."
                },
                new()
                {
                    Title = "Regression in authentication flow",
                    Severity = "Medium",
                    Mitigation = "Test the profile endpoint with a valid authenticated user after refresh."
                }
            },

            PullRequestTitle = $"Fix: stabilize {request.ProjectName} profile data after refresh",

            PullRequestSummary =
                "This PR fixes a profile data consistency issue by validating the full frontend-to-backend flow, " +
                "aligning the API response contract with UI expectations, and adding regression coverage for refresh behavior.",

            BobEvidenceChecklist = BuildBobEvidenceChecklist("bug diagnosis")
        };
    }

    private static DevFlowResult BuildFeatureResult(DevFlowRequest request)
    {
        return new DevFlowResult
        {
            AnalysisType = "Feature Delivery Plan",
            ScenarioLabel = "Export workflow feature",
            ConfidenceScore = 89,
            EstimatedTimeSaved = "2-3 hours saved",

            BobWorkflow = new List<string>
            {
                "Convert feature idea into acceptance criteria",
                "Identify UI and API changes",
                "Prepare exportable delivery artifacts"
            },

            RecommendedNextBobPrompts = new List<string>
            {
                "Ask Bob to review the export workflow and edge cases.",
                "Ask Bob to generate component tests for Markdown and JSON export."
            },

            ExecutiveSummary =
                $"BobGuard DevFlow analyzed a feature request for '{request.ProjectName}'. " +
                "The feature should be delivered as a small, testable increment with a clear UI entry point, API contract, validation path, and exportable outcome.",

            ImpactMap = new List<ImpactItem>
            {
                new()
                {
                    Layer = "Product",
                    FileOrModule = "User workflow / acceptance criteria",
                    Reason = "The feature needs a clear user journey and visible business value.",
                    Priority = "High"
                },
                new()
                {
                    Layer = "Frontend",
                    FileOrModule = "React components / interaction state",
                    Reason = "The feature requires UI controls, loading states, success feedback, and export actions.",
                    Priority = "High"
                },
                new()
                {
                    Layer = "Backend",
                    FileOrModule = "API response contract",
                    Reason = "The backend must return enough structured data for Markdown, JSON, and PR summary generation.",
                    Priority = "Medium"
                },
                new()
                {
                    Layer = "Documentation",
                    FileOrModule = "README / demo script / exported report",
                    Reason = "The feature should be easy for judges and developers to understand quickly.",
                    Priority = "Medium"
                }
            },

            ImplementationPlan = new List<string>
            {
                "Define the feature success criteria in one sentence.",
                "Use IBM Bob to identify which frontend and backend files are impacted.",
                "Create the smallest working version of the export workflow first.",
                "Add UI feedback for loading, success, copy, and download states.",
                "Validate the feature with Bug, Security, and Performance demo scenarios.",
                "Document how IBM Bob helped design and implement the feature.",
                "Export the final feature report for GitHub submission."
            },

            TestPlan = new List<TestPlanItem>
            {
                new()
                {
                    Type = "Component Test",
                    Scenario = "Render the export UI with valid analysis data.",
                    ExpectedResult = "The user can download Markdown, download JSON, and copy PR text."
                },
                new()
                {
                    Type = "Data Contract Test",
                    Scenario = "Generate exports from a full DevFlowResult payload.",
                    ExpectedResult = "All metadata, impact map, risks, tests, and Bob evidence appear in the exports."
                },
                new()
                {
                    Type = "Demo Test",
                    Scenario = "Run the feature during a short presentation.",
                    ExpectedResult = "The feature creates visible value within seconds."
                }
            },

            Risks = new List<RiskItem>
            {
                new()
                {
                    Title = "Scope creep",
                    Severity = "High",
                    Mitigation = "Keep the MVP focused on one complete and demo-ready workflow."
                },
                new()
                {
                    Title = "Export missing important metadata",
                    Severity = "Medium",
                    Mitigation = "Include analysis type, scenario label, confidence, time saved, and Bob evidence in exports."
                },
                new()
                {
                    Title = "Weak IBM Bob visibility",
                    Severity = "High",
                    Mitigation = "Attach Bob reports and highlight Bob-generated reasoning in the app."
                }
            },

            PullRequestTitle = $"Feature: add export workflow for {request.ProjectName}",

            PullRequestSummary =
                "This PR introduces a focused export workflow with Markdown report, JSON analysis package, and PR summary copy action. " +
                "The change is designed to make Bob-assisted delivery artifacts easier to review, share, and submit.",

            BobEvidenceChecklist = BuildBobEvidenceChecklist("feature planning")
        };
    }

    private static DevFlowResult BuildRefactorResult(DevFlowRequest request)
    {
        return new DevFlowResult
        {
            AnalysisType = "Refactor Strategy",
            ScenarioLabel = "Controller-to-service extraction",
            ConfidenceScore = 87,
            EstimatedTimeSaved = "3-4 hours saved",

            BobWorkflow = new List<string>
            {
                "Identify responsibilities mixed inside the controller",
                "Suggest service extraction boundaries",
                "Define behavior-preserving tests"
            },

            RecommendedNextBobPrompts = new List<string>
            {
                "Ask Bob to extract DevFlow analysis logic into a service layer.",
                "Ask Bob to generate characterization tests before refactoring."
            },

            ExecutiveSummary =
                $"BobGuard DevFlow analyzed a refactor request for '{request.ProjectName}'. " +
                "The goal is to improve maintainability without changing external behavior. The plan prioritizes safe extraction, tests, and rollback clarity.",

            ImpactMap = new List<ImpactItem>
            {
                new()
                {
                    Layer = "Architecture",
                    FileOrModule = "Controller / service boundaries",
                    Reason = "Business logic should be moved away from controllers into testable services.",
                    Priority = "High"
                },
                new()
                {
                    Layer = "Models",
                    FileOrModule = "DTOs / response models",
                    Reason = "Request and response shapes should remain stable while internals improve.",
                    Priority = "Medium"
                },
                new()
                {
                    Layer = "Tests",
                    FileOrModule = "Characterization and unit tests",
                    Reason = "Refactoring needs behavior protection to avoid silent regressions.",
                    Priority = "High"
                },
                new()
                {
                    Layer = "Documentation",
                    FileOrModule = "Architecture notes",
                    Reason = "The reason for the refactor should be clear to reviewers.",
                    Priority = "Medium"
                }
            },

            ImplementationPlan = new List<string>
            {
                "Use IBM Bob to summarize current responsibilities and identify tightly coupled code.",
                "Add or confirm tests around the current behavior before changing structure.",
                "Extract business logic into a dedicated service layer.",
                "Keep API contracts stable unless a breaking change is explicitly required.",
                "Run regression tests and compare responses before and after refactoring.",
                "Document the new architecture and the trade-offs.",
                "Prepare a PR with a safe rollback strategy."
            },

            TestPlan = new List<TestPlanItem>
            {
                new()
                {
                    Type = "Characterization Test",
                    Scenario = "Capture current behavior before refactoring.",
                    ExpectedResult = "The refactor preserves the same externally visible output."
                },
                new()
                {
                    Type = "Unit Test",
                    Scenario = "Test the extracted service logic independently.",
                    ExpectedResult = "Business rules are validated without requiring controller execution."
                },
                new()
                {
                    Type = "Integration Test",
                    Scenario = "Call the same API endpoint before and after refactor.",
                    ExpectedResult = "The endpoint response remains compatible."
                }
            },

            Risks = new List<RiskItem>
            {
                new()
                {
                    Title = "Behavior change during refactor",
                    Severity = "High",
                    Mitigation = "Use characterization tests before modifying internal structure."
                },
                new()
                {
                    Title = "Over-engineering",
                    Severity = "Medium",
                    Mitigation = "Extract only the boundaries needed for testability and clarity."
                },
                new()
                {
                    Title = "Unclear value to reviewers",
                    Severity = "Medium",
                    Mitigation = "Explain maintainability, testability, and future extension benefits in the PR."
                }
            },

            PullRequestTitle = $"Refactor: improve {request.ProjectName} delivery architecture",

            PullRequestSummary =
                "This PR improves internal structure while preserving external behavior. " +
                "It separates responsibilities, improves testability, and documents the architecture changes.",

            BobEvidenceChecklist = BuildBobEvidenceChecklist("refactor planning")
        };
    }

    private static DevFlowResult BuildSecurityResult(DevFlowRequest request)
    {
        return new DevFlowResult
        {
            AnalysisType = "Security Review",
            ScenarioLabel = "JWT and protected route audit",
            ConfidenceScore = 88,
            EstimatedTimeSaved = "3-5 hours saved",

            BobWorkflow = new List<string>
            {
                "Inspect authentication flow",
                "Map protected endpoints",
                "Identify token exposure risks"
            },

            RecommendedNextBobPrompts = new List<string>
            {
                "Ask Bob to review JWT validation and authorization attributes.",
                "Ask Bob to identify endpoints missing authorization checks."
            },

            ExecutiveSummary =
                $"BobGuard DevFlow analyzed a security request for '{request.ProjectName}'. " +
                $"The plan focuses on authentication, authorization, data exposure, token handling, and auditability for the stack ({request.TechStack}).",

            ImpactMap = new List<ImpactItem>
            {
                new()
                {
                    Layer = "Authentication",
                    FileOrModule = "JWT validation / login flow",
                    Reason = "Token generation, validation, expiration, and refresh behavior must be reviewed.",
                    Priority = "High"
                },
                new()
                {
                    Layer = "Authorization",
                    FileOrModule = "Protected endpoints / route guards",
                    Reason = "Sensitive endpoints must reject unauthenticated or unauthorized access.",
                    Priority = "High"
                },
                new()
                {
                    Layer = "Frontend",
                    FileOrModule = "Token storage / protected routes",
                    Reason = "Client-side storage and route protection can introduce exposure risks.",
                    Priority = "Medium"
                },
                new()
                {
                    Layer = "Audit",
                    FileOrModule = "Logs / security events",
                    Reason = "Security-sensitive actions should be traceable without leaking secrets.",
                    Priority = "Medium"
                }
            },

            ImplementationPlan = new List<string>
            {
                "Use IBM Bob to inspect the authentication and authorization flow across frontend and backend.",
                "List all protected endpoints and verify required authorization attributes or middleware.",
                "Review token lifetime, storage, and refresh behavior.",
                "Check whether sensitive user data is exposed in API responses or logs.",
                "Add negative tests for unauthorized and expired-token scenarios.",
                "Document security assumptions and residual risks.",
                "Prepare a PR with validation evidence and rollback plan."
            },

            TestPlan = new List<TestPlanItem>
            {
                new()
                {
                    Type = "Security Test",
                    Scenario = "Call protected endpoints without a token.",
                    ExpectedResult = "The API returns 401 Unauthorized."
                },
                new()
                {
                    Type = "Authorization Test",
                    Scenario = "Call an endpoint with a valid token but insufficient role.",
                    ExpectedResult = "The API returns 403 Forbidden where role-based access is required."
                },
                new()
                {
                    Type = "Frontend Test",
                    Scenario = "Refresh the app with an expired or missing token.",
                    ExpectedResult = "The user is redirected safely without exposing protected data."
                }
            },

            Risks = new List<RiskItem>
            {
                new()
                {
                    Title = "Token exposure",
                    Severity = "High",
                    Mitigation = "Avoid logging tokens and carefully evaluate storage strategy."
                },
                new()
                {
                    Title = "Missing authorization checks",
                    Severity = "High",
                    Mitigation = "Audit all sensitive endpoints and add explicit authorization requirements."
                },
                new()
                {
                    Title = "Sensitive data leakage",
                    Severity = "High",
                    Mitigation = "Review API response DTOs and remove unnecessary fields."
                }
            },

            PullRequestTitle = $"Security: harden {request.ProjectName} access flow",

            PullRequestSummary =
                "This PR reviews and strengthens authentication, authorization, token handling, and protected route behavior. " +
                "It adds validation steps for unauthorized access and documents remaining security assumptions.",

            BobEvidenceChecklist = BuildBobEvidenceChecklist("security review")
        };
    }

    private static DevFlowResult BuildPerformanceResult(DevFlowRequest request)
    {
        return new DevFlowResult
        {
            AnalysisType = "Performance Analysis",
            ScenarioLabel = "Dashboard latency investigation",
            ConfidenceScore = 86,
            EstimatedTimeSaved = "4-6 hours saved",

            BobWorkflow = new List<string>
            {
                "Locate slow endpoint path",
                "Check database aggregation risks",
                "Define before/after measurement plan"
            },

            RecommendedNextBobPrompts = new List<string>
            {
                "Ask Bob to inspect the dashboard stats endpoint for expensive queries.",
                "Ask Bob to suggest caching or projection improvements."
            },

            ExecutiveSummary =
                $"BobGuard DevFlow analyzed a performance request for '{request.ProjectName}'. " +
                "The plan focuses on measuring the bottleneck first, then optimizing API latency, database queries, payload size, and frontend rendering.",

            ImpactMap = new List<ImpactItem>
            {
                new()
                {
                    Layer = "Backend",
                    FileOrModule = "API endpoint latency",
                    Reason = "Slow response time may come from synchronous processing, expensive aggregation, or missing caching.",
                    Priority = "High"
                },
                new()
                {
                    Layer = "Database",
                    FileOrModule = "Queries / indexes / projections",
                    Reason = "Dashboard or analytics endpoints often degrade due to unoptimized queries or over-fetching.",
                    Priority = "High"
                },
                new()
                {
                    Layer = "Frontend",
                    FileOrModule = "Rendering / chart hydration",
                    Reason = "Large payloads or unnecessary re-renders can make the UI feel slow even when the API is acceptable.",
                    Priority = "Medium"
                },
                new()
                {
                    Layer = "Observability",
                    FileOrModule = "Logs / timings / metrics",
                    Reason = "Performance fixes must be supported by before/after measurements.",
                    Priority = "High"
                }
            },

            ImplementationPlan = new List<string>
            {
                "Capture baseline latency and identify whether the bottleneck is frontend, backend, database, or network.",
                "Use IBM Bob to inspect the endpoint path and identify expensive operations.",
                "Reduce over-fetching by returning only fields required by the UI.",
                "Optimize database queries using projection, indexing, or pre-aggregation where appropriate.",
                "Add caching only after measuring and validating data freshness requirements.",
                "Add before/after timing evidence to the PR.",
                "Document the expected performance improvement and any trade-offs."
            },

            TestPlan = new List<TestPlanItem>
            {
                new()
                {
                    Type = "Benchmark Test",
                    Scenario = "Measure endpoint response time before and after optimization.",
                    ExpectedResult = "The optimized endpoint shows measurable latency improvement."
                },
                new()
                {
                    Type = "Integration Test",
                    Scenario = "Load the dashboard with realistic data volume.",
                    ExpectedResult = "The UI receives complete data without timeout or visible delay."
                },
                new()
                {
                    Type = "Regression Test",
                    Scenario = "Verify that optimized queries return the same business values.",
                    ExpectedResult = "Performance improves without changing expected results."
                }
            },

            Risks = new List<RiskItem>
            {
                new()
                {
                    Title = "Optimizing without measurement",
                    Severity = "High",
                    Mitigation = "Record baseline and after-fix metrics before claiming improvement."
                },
                new()
                {
                    Title = "Stale cache data",
                    Severity = "Medium",
                    Mitigation = "Define cache duration and invalidation rules clearly."
                },
                new()
                {
                    Title = "Breaking data correctness",
                    Severity = "High",
                    Mitigation = "Compare optimized results with the original output using tests."
                }
            },

            PullRequestTitle = $"Performance: optimize {request.ProjectName} response flow",

            PullRequestSummary =
                "This PR improves performance by measuring the bottleneck, reducing unnecessary work, optimizing data access, " +
                "and validating the result with before/after evidence.",

            BobEvidenceChecklist = BuildBobEvidenceChecklist("performance analysis")
        };
    }

    private static DevFlowResult BuildGenericResult(DevFlowRequest request)
    {
        return new DevFlowResult
        {
            AnalysisType = "General Delivery Plan",
            ScenarioLabel = "Custom developer request",
            ConfidenceScore = 82,
            EstimatedTimeSaved = "1-2 hours saved",

            BobWorkflow = new List<string>
            {
                "Clarify developer request",
                "Map likely impacted layers",
                "Create safe implementation and validation plan"
            },

            RecommendedNextBobPrompts = new List<string>
            {
                "Ask Bob to inspect the repository areas related to this request.",
                "Ask Bob to suggest tests and risks for this change."
            },

            ExecutiveSummary =
                $"BobGuard DevFlow analyzed the request for '{request.ProjectName}'. " +
                "The result structures the work into impact mapping, implementation, tests, risks, PR preparation, and Bob evidence.",

            ImpactMap = new List<ImpactItem>
            {
                new()
                {
                    Layer = "Frontend",
                    FileOrModule = "UI workflow",
                    Reason = "The user-facing workflow may need to reflect the requested change.",
                    Priority = "Medium"
                },
                new()
                {
                    Layer = "Backend",
                    FileOrModule = "API / business logic",
                    Reason = "The backend may need to support or validate the requested behavior.",
                    Priority = "Medium"
                },
                new()
                {
                    Layer = "Quality",
                    FileOrModule = "Tests",
                    Reason = "Tests are required to make the change safe.",
                    Priority = "High"
                }
            },

            ImplementationPlan = new List<string>
            {
                "Clarify the expected behavior and acceptance criteria.",
                "Use IBM Bob to inspect relevant repository areas.",
                "Implement the smallest safe change.",
                "Add validation and tests.",
                "Prepare PR summary and Bob evidence."
            },

            TestPlan = new List<TestPlanItem>
            {
                new()
                {
                    Type = "Functional Test",
                    Scenario = "Validate the main user workflow.",
                    ExpectedResult = "The requested behavior works as expected."
                }
            },

            Risks = new List<RiskItem>
            {
                new()
                {
                    Title = "Ambiguous scope",
                    Severity = "Medium",
                    Mitigation = "Clarify expected behavior before implementation."
                }
            },

            PullRequestTitle = $"DevFlow: deliver request for {request.ProjectName}",

            PullRequestSummary =
                "This PR delivers the requested change with impact mapping, tests, risk analysis, and Bob evidence.",

            BobEvidenceChecklist = BuildBobEvidenceChecklist("delivery planning")
        };
    }

    private static List<string> BuildBobEvidenceChecklist(string workflow)
    {
        return new List<string>
        {
            $"IBM Bob used for {workflow}.",
            "IBM Bob used to understand repository structure and code ownership.",
            "IBM Bob used to identify impacted files, modules, or layers.",
            "IBM Bob used to generate implementation strategy and sequencing.",
            "IBM Bob used to suggest tests, risks, and validation steps.",
            "IBM Bob report exported and committed to the public GitHub repository."
        };
    }
}
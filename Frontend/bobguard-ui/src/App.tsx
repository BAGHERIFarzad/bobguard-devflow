import { useMemo, useState, type ReactNode } from "react";
import axios from "axios";
import {
  AlertTriangle,
  ArrowRight,
  Brain,
  CheckCircle2,
  ChevronRight,
  ClipboardList,
  Code2,
  Copy,
  Download,
  FileJson,
  FileText,
  Gauge,
  GitPullRequest,
  Layers3,
  Loader2,
  Rocket,
  ShieldCheck,
  Sparkles,
  TestTube2,
  Zap,
} from "lucide-react";
import "./App.css";

type DevFlowRequest = {
  projectName: string;
  requestType: string;
  techStack: string;
  description: string;
  logs: string;
  repositoryNotes: string;
};

type ImpactItem = {
  layer: string;
  fileOrModule: string;
  reason: string;
  priority: string;
};

type RiskItem = {
  title: string;
  severity: string;
  mitigation: string;
};

type TestPlanItem = {
  type: string;
  scenario: string;
  expectedResult: string;
};

type DevFlowResult = {
  analysisType: string;
  scenarioLabel: string;
  confidenceScore: number;
  estimatedTimeSaved: string;

  executiveSummary: string;

  impactMap: ImpactItem[];
  implementationPlan: string[];
  testPlan: TestPlanItem[];
  risks: RiskItem[];

  pullRequestTitle: string;
  pullRequestSummary: string;

  bobWorkflow?: string[];
  recommendedNextBobPrompts?: string[];
  bobEvidenceChecklist?: string[];
};

type ActiveTab =
  | "overview"
  | "impact"
  | "plan"
  | "tests"
  | "risks"
  | "pr"
  | "bob"
  | "export";

type DemoTemplate = "bug" | "feature" | "refactor" | "security" | "performance";

const API_URL = "http://localhost:5226/api/DevFlow/analyze";
const TEMPLATE_API_URL = "http://localhost:5226/api/DevFlow/templates";

const safeArray = (items?: string[]) => (Array.isArray(items) ? items : []);

const requestTypes = ["Bug", "Feature", "Refactor", "Security", "Performance"];

const tabs: { id: ActiveTab; label: string; icon: ReactNode }[] = [
  { id: "overview", label: "Overview", icon: <Gauge size={16} /> },
  { id: "impact", label: "Impact Map", icon: <Layers3 size={16} /> },
  { id: "plan", label: "Plan", icon: <Rocket size={16} /> },
  { id: "tests", label: "Tests", icon: <TestTube2 size={16} /> },
  { id: "risks", label: "Risks", icon: <AlertTriangle size={16} /> },
  { id: "pr", label: "PR Pack", icon: <GitPullRequest size={16} /> },
  { id: "bob", label: "Bob Evidence", icon: <Brain size={16} /> },
  { id: "export", label: "Export", icon: <Download size={16} /> },
];

function App() {
  const [form, setForm] = useState<DevFlowRequest>({
    projectName: "Customer Portal",
    requestType: "Bug",
    techStack: ".NET 10, React, TypeScript, SQL Server",
    description:
      "The user profile avatar is uploaded successfully but disappears after refreshing the page.",
    logs: "GET /api/auth/me returns user data without avatarUrl.",
    repositoryNotes:
      "Frontend uses Profile.tsx. Backend uses AuthController and user profile endpoint.",
  });

  const [result, setResult] = useState<DevFlowResult | null>(null);
  const [analyzedRequest, setAnalyzedRequest] = useState<DevFlowRequest | null>(
    null
  );
  const [activeTab, setActiveTab] = useState<ActiveTab>("overview");
  const [loading, setLoading] = useState(false);
  const [copied, setCopied] = useState(false);

  const updateField = (field: keyof DevFlowRequest, value: string) => {
    setForm((prev) => ({ ...prev, [field]: value }));
  };

  const metrics = useMemo(() => {
    if (!result) {
      return {
        impactedAreas: 0,
        steps: 0,
        tests: 0,
        risks: 0,
      };
    }

    return {
      impactedAreas: result.impactMap.length,
      steps: result.implementationPlan.length,
      tests: result.testPlan.length,
      risks: result.risks.length,
    };
  }, [result]);

  const loadTemplate = async (type: DemoTemplate) => {
    try {
      setLoading(true);
      setCopied(false);
      setResult(null);
      setAnalyzedRequest(null);
      setActiveTab("overview");

      const templateResponse = await axios.get<DevFlowRequest>(
        `${TEMPLATE_API_URL}/${type}`
      );

      const template = templateResponse.data;
      setForm(template);

      const analysisResponse = await axios.post<DevFlowResult>(
        API_URL,
        template
      );

      setResult(analysisResponse.data);
      setAnalyzedRequest(template);
      setActiveTab("overview");
    } catch (error) {
      console.error("Template analysis failed:", error);
      alert("Template analysis failed. Please check the backend.");
    } finally {
      setLoading(false);
    }
  };

  const generatePlan = async () => {
    try {
      setLoading(true);
      setCopied(false);

      const payload = { ...form };
      const response = await axios.post<DevFlowResult>(API_URL, payload);

      setResult(response.data);
      setAnalyzedRequest(payload);
      setActiveTab("overview");
    } catch (error) {
      console.error("Analysis failed:", error);
      alert("Analysis failed. Please check that the backend is running.");
    } finally {
      setLoading(false);
    }
  };

  const buildPrText = () => {
    if (!result) return "";

    return `# ${result.pullRequestTitle}

${result.pullRequestSummary}

## Analysis Metadata
- Analysis type: ${result.analysisType}
- Scenario: ${result.scenarioLabel}
- Confidence score: ${result.confidenceScore}%
- Estimated time saved: ${result.estimatedTimeSaved}

## Implementation Plan
${result.implementationPlan
  .map((item, index) => `${index + 1}. ${item}`)
  .join("\n")}

## Test Plan
${result.testPlan
  .map(
    (item) =>
      `- ${item.type}: ${item.scenario}\n  Expected: ${item.expectedResult}`
  )
  .join("\n")}

## Risks
${result.risks
  .map((risk) => `- ${risk.severity}: ${risk.title} — ${risk.mitigation}`)
  .join("\n")}

## IBM Bob Workflow
${safeArray(result.bobWorkflow).map((item) => `- ${item}`).join("\n")}

## Recommended Next Bob Prompts
${safeArray(result.recommendedNextBobPrompts).map((item) => `- ${item}`).join("\n")}

## IBM Bob Evidence
${safeArray(result.bobEvidenceChecklist).map((item) => `- ${item}`).join("\n")}
`;
  };

  const copyPrSummary = async () => {
    if (!result) return;

    await navigator.clipboard.writeText(buildPrText());
    setCopied(true);

    setTimeout(() => setCopied(false), 1800);
  };

  const buildMarkdownReport = () => {
    if (!result) return "";

    const request = analyzedRequest ?? form;

    return `# BobGuard DevFlow Report

## Project
${request.projectName}

## Request Type
${request.requestType}

## Tech Stack
${request.techStack}

## Original Request
${request.description}

## Logs / Error Message
${request.logs || "No logs provided."}

## Repository Notes
${request.repositoryNotes || "No repository notes provided."}

---

## Analysis Metadata

- **Analysis type:** ${result.analysisType}
- **Scenario:** ${result.scenarioLabel}
- **Confidence score:** ${result.confidenceScore}%
- **Estimated time saved:** ${result.estimatedTimeSaved}

---

## Executive Summary

${result.executiveSummary}

---

## Repository Impact Map

${result.impactMap
  .map(
    (item) => `### ${item.layer}

- **Priority:** ${item.priority}
- **File / Module:** ${item.fileOrModule}
- **Reason:** ${item.reason}
`
  )
  .join("\n")}

---

## Implementation Plan

${result.implementationPlan
  .map((item, index) => `${index + 1}. ${item}`)
  .join("\n")}

---

## Test Strategy

${result.testPlan
  .map(
    (item) => `### ${item.type}

- **Scenario:** ${item.scenario}
- **Expected Result:** ${item.expectedResult}
`
  )
  .join("\n")}

---

## Risk Radar

${result.risks
  .map(
    (risk) => `### ${risk.title}

- **Severity:** ${risk.severity}
- **Mitigation:** ${risk.mitigation}
`
  )
  .join("\n")}

---

## Pull Request Pack

### PR Title

${result.pullRequestTitle}

### PR Summary

${result.pullRequestSummary}

---

## IBM Bob Workflow

${safeArray(result.bobWorkflow).map((item) => `- ${item}`).join("\n")}

---

## Recommended Next Bob Prompts

${safeArray(result.recommendedNextBobPrompts).map((item) => `- ${item}`).join("\n")}

---

## IBM Bob Evidence

${safeArray(result.bobEvidenceChecklist).map((item) => `- ${item}`).join("\n")}

---

Generated by BobGuard DevFlow for the IBM Bob Hackathon.
`;
  };

  const downloadFile = (filename: string, content: string, type: string) => {
    const blob = new Blob([content], { type });
    const url = URL.createObjectURL(blob);

    const link = document.createElement("a");
    link.href = url;
    link.download = filename;
    document.body.appendChild(link);
    link.click();
    link.remove();

    URL.revokeObjectURL(url);
  };

  const exportMarkdown = () => {
    const markdown = buildMarkdownReport();
    downloadFile("bobguard-devflow-report.md", markdown, "text/markdown");
  };

  const exportJson = () => {
    if (!result) return;

    const payload = {
      request: analyzedRequest ?? form,
      result,
      generatedAt: new Date().toISOString(),
      project: "BobGuard DevFlow",
      hackathon: "IBM Bob Hackathon",
    };

    downloadFile(
      "bobguard-devflow-report.json",
      JSON.stringify(payload, null, 2),
      "application/json"
    );
  };

  return (
    <main className="app">
      <header className="topbar">
        <div className="brand">
          <div className="brand-mark">
            <Brain size={22} />
          </div>

          <div>
            <strong>BobGuard DevFlow</strong>
            <span>Powered by IBM Bob · Evidence-first delivery</span>
          </div>
        </div>

        <div className="topbar-actions">
          <span className="status-dot" />
          <span>IBM Bob evidence mode</span>

          <button onClick={generatePlan} disabled={loading}>
            {loading ? (
              <Loader2 className="spin" size={17} />
            ) : (
              <Zap size={17} />
            )}
            Run Analysis
          </button>
        </div>
      </header>

      <section className="hero-strip">
        <div>
          <div className="eyebrow">
            <Sparkles size={16} />
            Repository-aware delivery cockpit
          </div>

          <h1>
            From messy developer request to
            <span> verified delivery package.</span>
          </h1>

          <p>
            BobGuard DevFlow turns bugs, feature requests, build errors, and
            repository notes into an impact map, implementation plan, tests,
            risks, PR summary, and IBM Bob evidence trail.
          </p>
        </div>

        <div className="hero-proof">
          <div>
            <strong>48h</strong>
            <span>Hackathon-ready MVP</span>
          </div>

          <div>
            <strong>7</strong>
            <span>Delivery sections</span>
          </div>

          <div>
            <strong>Bob</strong>
            <span>Evidence-first workflow</span>
          </div>

          <div>
            <strong>5</strong>
            <span>Scenario-specific templates</span>
          </div>
        </div>
      </section>

      <section className="cockpit">
        <aside className="command-panel">
          <div className="panel-header">
            <ClipboardList size={21} />

            <div>
              <h2>New Analysis</h2>
              <p>Describe the dev problem. BobGuard structures the delivery.</p>
            </div>
          </div>

          <div className="template-block">
            <span>Demo templates</span>

            <div className="template-grid">
              <button type="button" onClick={() => loadTemplate("bug")}>
                Bug
              </button>

              <button type="button" onClick={() => loadTemplate("feature")}>
                Feature
              </button>

              <button type="button" onClick={() => loadTemplate("security")}>
                Security
              </button>

              <button type="button" onClick={() => loadTemplate("performance")}>
                Performance
              </button>

              <button type="button" onClick={() => loadTemplate("refactor")}>
                Refactor
              </button>
            </div>
          </div>

          <div className="form-row">
            <label>
              Project name
              <input
                value={form.projectName}
                onChange={(e) => updateField("projectName", e.target.value)}
              />
            </label>

            <label>
              Request type
              <select
                value={form.requestType}
                onChange={(e) => updateField("requestType", e.target.value)}
              >
                {requestTypes.map((type) => (
                  <option key={type}>{type}</option>
                ))}
              </select>
            </label>
          </div>

          <label>
            Tech stack
            <input
              value={form.techStack}
              onChange={(e) => updateField("techStack", e.target.value)}
            />
          </label>

          <label>
            Description
            <textarea
              rows={5}
              value={form.description}
              onChange={(e) => updateField("description", e.target.value)}
            />
          </label>

          <label>
            Logs / error message
            <textarea
              rows={3}
              value={form.logs}
              onChange={(e) => updateField("logs", e.target.value)}
            />
          </label>

          <label>
            Repository notes
            <textarea
              rows={3}
              value={form.repositoryNotes}
              onChange={(e) => updateField("repositoryNotes", e.target.value)}
            />
          </label>

          <button
            className="primary-button"
            onClick={generatePlan}
            disabled={loading}
          >
            {loading ? (
              <Loader2 className="spin" size={18} />
            ) : (
              <ArrowRight size={18} />
            )}
            {loading ? "Building Bob-assisted delivery package..." : "Generate DevFlow Plan"}
          </button>
        </aside>

        <section className="result-area">
          {!result ? (
            <EmptyState loading={loading} />
          ) : (
            <>
              {analyzedRequest && (
                <ResultHeader request={analyzedRequest} result={result} />
              )}

              <div className="metrics-grid">
                <MetricCard label="Impacted areas" value={metrics.impactedAreas} />
                <MetricCard label="Plan steps" value={metrics.steps} />
                <MetricCard label="Test scenarios" value={metrics.tests} />
                <MetricCard label="Risks detected" value={metrics.risks} />
              </div>

              <div className="tabs">
                {tabs.map((tab) => (
                  <button
                    key={tab.id}
                    className={activeTab === tab.id ? "active" : ""}
                    onClick={() => setActiveTab(tab.id)}
                  >
                    {tab.icon}
                    {tab.label}
                  </button>
                ))}
              </div>

              <div className="tab-content">
                {activeTab === "overview" && (
                  <Overview result={result} request={analyzedRequest ?? form} />
                )}

                {activeTab === "impact" && (
                  <ImpactMap items={result.impactMap} />
                )}

                {activeTab === "plan" && (
                  <ImplementationPlan items={result.implementationPlan} />
                )}

                {activeTab === "tests" && (
                  <TestStrategy items={result.testPlan} />
                )}

                {activeTab === "risks" && <RiskRadar items={result.risks} />}

                {activeTab === "pr" && (
                  <PullRequestPack
                    result={result}
                    copied={copied}
                    onCopy={copyPrSummary}
                  />
                )}

                {activeTab === "bob" && (
                  <BobEvidence
                    items={result.bobEvidenceChecklist}
                    request={analyzedRequest ?? form}
                    result={result}
                  />
                )}

                {activeTab === "export" && (
                  <ExportCenter
                    onExportMarkdown={exportMarkdown}
                    onExportJson={exportJson}
                    onCopyPr={copyPrSummary}
                    copied={copied}
                  />
                )}
              </div>
            </>
          )}
        </section>
      </section>
    </main>
  );
}

function EmptyState({ loading }: { loading: boolean }) {
  return (
    <div className="empty-state">
      <div className="empty-orb">
        {loading ? <Loader2 className="spin" size={54} /> : <Code2 size={54} />}
      </div>

      <h2>
        {loading
          ? "IBM Bob workflow is being structured..."
          : "Your cockpit is ready."}
      </h2>

      <p>
        Generate an analysis to display a clean, full-width delivery dashboard
        with tabs for impact, plan, tests, risks, pull request pack, and IBM Bob
        evidence.
      </p>

      <div className="loading-pipeline">
        <span className={loading ? "active" : ""}>Read request</span>
        <ChevronRight size={15} />
        <span className={loading ? "active" : ""}>Build Bob workflow</span>
        <ChevronRight size={15} />
        <span className={loading ? "active" : ""}>Prepare evidence</span>
      </div>
    </div>
  );
}

function ResultHeader({
  request,
  result,
}: {
  request: DevFlowRequest;
  result: DevFlowResult;
}) {
  return (
    <article className={`result-header ${request.requestType.toLowerCase()}`}>
      <div>
        <span className="result-kicker">{result.analysisType}</span>

        <h2>
          {result.scenarioLabel} — {request.projectName}
        </h2>

        <p>{request.description}</p>

        <div className="result-meta">
          <span>Confidence: {result.confidenceScore}%</span>
          <span>{result.estimatedTimeSaved}</span>
          <span>{request.requestType}</span>
        </div>
      </div>

      <div className="result-badge">
        <Brain size={18} />
        IBM Bob assisted
      </div>
    </article>
  );
}

function MetricCard({ label, value }: { label: string; value: number }) {
  return (
    <article className="metric-card">
      <strong>{value}</strong>
      <span>{label}</span>
    </article>
  );
}

function Overview({
  result,
  request,
}: {
  result: DevFlowResult;
  request: DevFlowRequest;
}) {
  const withBobText: Record<string, string> = {
    Bug: "Bob helps trace the issue across UI, API contract, persistence, and regression tests.",
    Feature:
      "Bob helps convert the idea into user workflow, API needs, acceptance criteria, and exportable delivery.",
    Refactor:
      "Bob helps identify coupling, safe extraction points, behavior-preserving tests, and rollback strategy.",
    Security:
      "Bob helps inspect authentication, authorization, token handling, route guards, and data exposure risks.",
    Performance:
      "Bob helps focus on measurement, bottlenecks, database access, payload size, and before/after validation.",
  };

  const traditionalText: Record<string, string> = {
    Bug: "Developers manually reproduce, inspect logs, trace API responses, and guess affected files.",
    Feature:
      "Teams manually transform ideas into tasks, UI changes, API needs, tests, and PR notes.",
    Refactor:
      "Developers manually inspect coupling and risk changing behavior without enough safety checks.",
    Security:
      "Security review often requires manually checking endpoints, tokens, roles, and frontend guards.",
    Performance:
      "Teams often optimize without first proving where the bottleneck is.",
  };

  return (
    <div className="overview-grid">
      <article className="large-card">
        <div className="card-title">
          <ShieldCheck />
          <h3>Executive Summary</h3>
        </div>

        <p>{result.executiveSummary}</p>
      </article>

      <article className="large-card comparison-card">
        <div className="card-title">
          <Zap />
          <h3>Why this {request.requestType.toLowerCase()} workflow matters</h3>
        </div>

        <div className="comparison-grid">
          <div>
            <span>Traditional workflow</span>
            <strong>Manual investigation</strong>
            <p>{traditionalText[request.requestType] ?? traditionalText.Bug}</p>
          </div>

          <div>
            <span>With BobGuard + IBM Bob</span>
            <strong>Repository-aware delivery</strong>
            <p>{withBobText[request.requestType] ?? withBobText.Bug}</p>
          </div>
        </div>
      </article>
    </div>
  );
}

function ImpactMap({ items }: { items: ImpactItem[] }) {
  return (
    <div className="impact-table">
      {items.map((item, index) => (
        <article className="impact-row" key={index}>
          <div>
            <span className={`pill ${item.priority.toLowerCase()}`}>
              {item.priority}
            </span>
            <h3>{item.layer}</h3>
          </div>

          <div>
            <strong>{item.fileOrModule}</strong>
            <p>{item.reason}</p>
          </div>
        </article>
      ))}
    </div>
  );
}

function ImplementationPlan({ items }: { items: string[] }) {
  return (
    <ol className="plan-list">
      {items.map((item, index) => (
        <li key={index}>
          <span>{index + 1}</span>
          <p>{item}</p>
        </li>
      ))}
    </ol>
  );
}

function TestStrategy({ items }: { items: TestPlanItem[] }) {
  return (
    <div className="vertical-list">
      {items.map((item, index) => (
        <article className="list-card" key={index}>
          <CheckCircle2 />
          <div>
            <h3>{item.type}</h3>
            <p>{item.scenario}</p>
            <small>{item.expectedResult}</small>
          </div>
        </article>
      ))}
    </div>
  );
}

function RiskRadar({ items }: { items: RiskItem[] }) {
  return (
    <div className="vertical-list">
      {items.map((risk, index) => (
        <article className="list-card risk" key={index}>
          <AlertTriangle />
          <div>
            <h3>
              {risk.title}
              <span>{risk.severity}</span>
            </h3>
            <p>{risk.mitigation}</p>
          </div>
        </article>
      ))}
    </div>
  );
}

function PullRequestPack({
  result,
  copied,
  onCopy,
}: {
  result: DevFlowResult;
  copied: boolean;
  onCopy: () => void;
}) {
  return (
    <article className="large-card pr-pack">
      <div className="card-title">
        <GitPullRequest />
        <h3>Pull Request Pack</h3>
      </div>

      <div className="code-panel">
        <span>PR Title</span>
        <strong>{result.pullRequestTitle}</strong>
      </div>

      <div className="code-panel">
        <span>PR Summary</span>
        <p>{result.pullRequestSummary}</p>
      </div>

      <button className="secondary-button" onClick={onCopy}>
        {copied ? <CheckCircle2 size={18} /> : <Copy size={18} />}
        {copied ? "Copied!" : "Copy PR Summary"}
      </button>
    </article>
  );
}

function BobEvidence({
  items,
  request,
  result,
}: {
  items?: string[];
  request: DevFlowRequest;
  result: DevFlowResult;
}) {
  const workflow = safeArray(result.bobWorkflow);
  const prompts = safeArray(result.recommendedNextBobPrompts);
  const evidenceItems = safeArray(items);

  return (
    <div className="bob-evidence">
      <article className={`bob-hero ${request.requestType.toLowerCase()}`}>
        <div>
          <div className="eyebrow">
            <Brain size={16} />
            IBM Bob evidence trail
          </div>

          <h2>
            {(result.analysisType || request.requestType) + " powered by IBM Bob workflow."}
          </h2>

          <p>
            BobGuard turns Bob-assisted repository reasoning into a structured
            delivery package: workflow, risks, tests, PR summary, and exportable
            evidence.
          </p>
        </div>
      </article>

      <div className="overview-grid">
        <article className="large-card">
          <div className="card-title">
            <Brain />
            <h3>Bob Workflow</h3>
          </div>

          {workflow.length > 0 ? (
            <ol className="plan-list">
              {workflow.map((step, index) => (
                <li key={index}>
                  <span>{index + 1}</span>
                  <p>{step}</p>
                </li>
              ))}
            </ol>
          ) : (
            <p className="empty-copy">
              No Bob workflow metadata was returned by the API yet. Rebuild the
              backend and run the analysis again.
            </p>
          )}
        </article>

        <article className="large-card">
          <div className="card-title">
            <Sparkles />
            <h3>Recommended Next Bob Prompts</h3>
          </div>

          {prompts.length > 0 ? (
            <div className="vertical-list">
              {prompts.map((prompt, index) => (
                <article className="list-card bob" key={index}>
                  <CheckCircle2 />
                  <div>
                    <h3>Prompt {index + 1}</h3>
                    <p>{prompt}</p>
                  </div>
                </article>
              ))}
            </div>
          ) : (
            <p className="empty-copy">
              No recommended Bob prompts were returned by the API yet.
            </p>
          )}
        </article>
      </div>

      <div className="vertical-list">
        {evidenceItems.length > 0 ? (
          evidenceItems.map((item, index) => (
            <article className="list-card bob" key={index}>
              <CheckCircle2 />
              <div>
                <h3>Evidence point {index + 1}</h3>
                <p>{item}</p>
              </div>
            </article>
          ))
        ) : (
          <article className="list-card bob">
            <CheckCircle2 />
            <div>
              <h3>Evidence pending</h3>
              <p>
                No evidence checklist was returned. Re-run the backend after the
                latest DevFlowResult update.
              </p>
            </div>
          </article>
        )}
      </div>
    </div>
  );
}

function ExportCenter({
  onExportMarkdown,
  onExportJson,
  onCopyPr,
  copied,
}: {
  onExportMarkdown: () => void;
  onExportJson: () => void;
  onCopyPr: () => void;
  copied: boolean;
}) {
  return (
    <div className="export-center">
      <article className="bob-hero">
        <div>
          <div className="eyebrow">
            <Download size={16} />
            Export delivery package
          </div>

          <h2>Turn the analysis into judge-ready deliverables.</h2>

          <p>
            Export a Markdown report for GitHub, a JSON report for traceability,
            and a PR summary for real engineering workflow usage.
          </p>
        </div>
      </article>

      <div className="export-grid">
        <button className="export-card" onClick={onExportMarkdown}>
          <FileText size={26} />
          <strong>Export Markdown</strong>
          <span>GitHub-ready delivery report</span>
        </button>

        <button className="export-card" onClick={onExportJson}>
          <FileJson size={26} />
          <strong>Export JSON</strong>
          <span>Structured analysis package</span>
        </button>

        <button className="export-card" onClick={onCopyPr}>
          {copied ? <CheckCircle2 size={26} /> : <Copy size={26} />}
          <strong>{copied ? "Copied!" : "Copy PR Summary"}</strong>
          <span>Ready for pull request description</span>
        </button>
      </div>
    </div>
  );
}

export default App;
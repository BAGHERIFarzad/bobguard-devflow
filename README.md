# BobGuard DevFlow

<p align="center">
  <strong>Repository-Aware Delivery Command Center powered by IBM Bob</strong>
</p>

<p align="center">
  Turn messy developer requests into structured engineering delivery packages.
</p>

<p align="center">
  <img alt="Backend" src="https://img.shields.io/badge/Backend-ASP.NET%20Core-512BD4?style=for-the-badge" />
  <img alt="Frontend" src="https://img.shields.io/badge/Frontend-React%20%2B%20TypeScript-61DAFB?style=for-the-badge" />
  <img alt="IBM Bob" src="https://img.shields.io/badge/IBM%20Bob-Hackathon-0F62FE?style=for-the-badge" />
  <img alt="Status" src="https://img.shields.io/badge/Status-Demo%20Ready-22C55E?style=for-the-badge" />
</p>

---

## Overview

**BobGuard DevFlow** is a hackathon project built for the **IBM Bob Hackathon**.

It transforms developer requests — bugs, feature ideas, refactoring goals, security reviews, and performance issues — into structured delivery packages that teams can understand, validate, export, and reuse.

Instead of leaving developers with scattered notes, BobGuard DevFlow generates:

- Analysis metadata
- Executive summary
- Repository impact map
- Implementation plan
- Test strategy
- Risk radar
- Pull request pack
- IBM Bob workflow
- Recommended next IBM Bob prompts
- Exportable Markdown and JSON reports

---

## Problem

Modern software teams lose time turning unclear developer requests into actionable work.

A single bug report or feature request often requires developers to manually:

- understand repository context
- identify impacted files and layers
- estimate risk
- define implementation steps
- create tests
- prepare a pull request summary
- document the reasoning behind the work

This process is repetitive, inconsistent, and difficult to audit.

---

## Solution

BobGuard DevFlow acts as a **delivery command center**.

It takes a developer request and converts it into a structured delivery package that is easy to understand, validate, export, and share.

The goal is not to replace developers.

The goal is to help developers move from **chaos to clarity faster**.

---

## How IBM Bob Was Used

IBM Bob was used as an AI development partner throughout the project.

Bob helped with:

- Backend architecture review
- Frontend cockpit design review
- Output quality improvement
- Demo mode validation
- Final demo flow review
- Testing and validation review
- Identifying gaps in IBM Bob visibility
- Improving the submission story

All IBM Bob evidence reports are stored in the `bob-reports/` folder.

---

## IBM Bob Evidence Reports

```txt
bob-reports/
├── 01-backend-review.md
├── 02-frontend-review.md
├── 03-backend-output-quality-review.md
├── 04-demo-mode-frontend-review.md
├── 05-final-demo-flow-review.md
├── 06-testing-validation-review.md
├── 07-testing-validation-review-final.md
└── 08-api-test-results.md
```

These reports demonstrate how IBM Bob assisted the project from early architecture to final validation.

---

## Core Features

### 1. Scenario-Specific DevFlow Analysis

Supported request types:

| Request Type | Output Focus |
|---|---|
| Bug | Reproduction path, impacted contract, regression tests |
| Feature | Acceptance criteria, UI/API changes, exportable delivery |
| Refactor | Safe extraction, behavior preservation, architecture clarity |
| Security | Authentication, authorization, token handling, exposure risks |
| Performance | Bottleneck analysis, query/API optimization, validation metrics |

Each request type returns different:

- Analysis type
- Scenario label
- Confidence score
- Estimated time saved
- Impact map
- Implementation plan
- Test strategy
- Risk radar
- IBM Bob workflow
- Recommended next Bob prompts

### 2. Demo Templates

The frontend includes one-click demo templates:

- Bug demo
- Feature demo
- Refactor demo
- Security demo
- Performance demo

Each template automatically loads a realistic developer scenario and generates a request-specific delivery package.

### 3. Bob Evidence Tab

The **Bob Evidence** tab makes IBM Bob visible in the workflow.

It displays:

- IBM Bob workflow steps
- Recommended next IBM Bob prompts
- Bob evidence checklist

This helps judges understand that IBM Bob was not hidden in the background. It is part of the delivery story.

### 4. Export Center

BobGuard DevFlow exports generated delivery packages as:

- Markdown report
- JSON report
- Pull request summary

This makes the output useful beyond the demo and easy to attach to a repository or PR.

---

## Tech Stack

### Backend

- ASP.NET Core Web API
- C#
- Swagger / OpenAPI

### Frontend

- React
- TypeScript
- Vite
- Axios
- Lucide React
- Custom CSS design system

---

## Architecture

```txt
bobguard-devflow/
├── Backend/
│   └── BobGuard.Api/
│       ├── Controllers/
│       │   └── DevFlowController.cs
│       ├── Models/
│       │   ├── DevFlowRequest.cs
│       │   ├── DevFlowResult.cs
│       │   ├── ImpactItem.cs
│       │   ├── RiskItem.cs
│       │   └── TestPlanItem.cs
│       └── Program.cs
│
├── Frontend/
│   └── bobguard-ui/
│       ├── src/
│       │   ├── App.tsx
│       │   ├── App.css
│       │   ├── index.css
│       │   └── main.tsx
│       └── package.json
│
├── bob-reports/
├── pitch/
├── scripts/
└── README.md
```

---

## API Endpoints

### Analyze a Developer Request

```http
POST /api/DevFlow/analyze
```

Example request:

```json
{
  "projectName": "Customer Portal",
  "requestType": "Bug",
  "techStack": ".NET 10, React, TypeScript, SQL Server",
  "description": "The user profile avatar is uploaded successfully but disappears after refreshing the page.",
  "logs": "GET /api/auth/me returns user data without avatarUrl.",
  "repositoryNotes": "Frontend uses Profile.tsx. Backend uses AuthController and user profile endpoint."
}
```

### Load a Demo Template

```http
GET /api/DevFlow/templates/{type}
```

Supported values:

```txt
bug
feature
refactor
security
performance
```

### Get API Metrics

```http
GET /api/DevFlow/metrics
```

---

## Testing

API validation was performed using PowerShell scripts in the `scripts/` folder.

```txt
scripts/
├── test-api.ps1
└── test-validation.ps1
```

Run the API test:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\test-api.ps1
```

Validated results:

| Test | Status |
|---|---|
| Bug template | PASS |
| Feature template | PASS |
| Security template | PASS |
| Performance template | PASS |
| Refactor template | PASS |
| Bug analysis | PASS |
| Feature analysis | PASS |
| Security analysis | PASS |
| Performance analysis | PASS |
| Refactor analysis | PASS |
| Missing project name validation | PASS |
| Missing description validation | PASS |

---

## Setup Instructions

### Prerequisites

- .NET SDK
- Node.js and npm

### 1. Run the Backend

```bash
cd Backend/BobGuard.Api
dotnet restore
dotnet run
```

The API runs on:

```txt
http://localhost:5226
```

Swagger:

```txt
http://localhost:5226/swagger
```

### 2. Run the Frontend

```bash
cd Frontend/bobguard-ui
npm install
npm run dev
```

The frontend runs on:

```txt
http://localhost:5173
```

---

## Demo Flow

Recommended demo sequence:

1. Open the app.
2. Click the **Bug** demo template.
3. Show the generated result header:
   - Analysis type
   - Scenario label
   - Confidence score
   - Estimated time saved
4. Open **Impact Map**.
5. Open **Plan**.
6. Open **Tests** and **Risks**.
7. Open **Bob Evidence**.
8. Show:
   - IBM Bob workflow
   - Recommended next IBM Bob prompts
   - Evidence checklist
9. Open **Export**.
10. Export Markdown, export JSON, or copy the PR summary.

---

## Why This Matters

BobGuard DevFlow helps developers move faster by transforming unclear requests into structured delivery artifacts.

It is useful for:

- onboarding developers into an unfamiliar repository
- preparing implementation plans
- documenting AI-assisted reasoning
- creating PR summaries
- identifying risks before coding
- standardizing delivery workflows

---

## Hackathon Value

This project directly aligns with the IBM Bob Hackathon challenge:

> Build solutions that improve how software is built.

BobGuard DevFlow shows how IBM Bob can support real development workflows by turning repository-aware reasoning into repeatable delivery outputs.

---

## Future Improvements

Planned next steps:

- Connect directly to GitHub repositories
- Attach uploaded IBM Bob reports to each analysis
- Persist analysis history
- Add authentication
- Generate GitHub issues automatically
- Generate pull request templates
- Add real repository file mapping
- Add CI validation for generated plans

---

## Submission Summary

BobGuard DevFlow is a repository-aware delivery command center that transforms developer chaos into verified delivery packages.

It demonstrates how IBM Bob can support developers not only by answering questions, but by helping structure the full delivery workflow from request to implementation plan, tests, risks, PR summary, and exportable evidence.

---

## License

This project was created for the IBM Bob Hackathon.

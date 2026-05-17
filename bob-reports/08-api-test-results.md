
PS C:\Users\farza\Desktop\All Hackathon\IBM Bob hackathon 15 mai\Code\bobguard-devflow> # BobGuard DevFlow API Testing Script
>> # Run this while the backend is running on http://localhost:5226
>> 
>> $baseUrl = "http://localhost:5226/api/DevFlow"
>> 
>> Write-Host "========================================" -ForegroundColor Cyan
>> Write-Host "BobGuard DevFlow - API Testing" -ForegroundColor Cyan
>> Write-Host "========================================" -ForegroundColor Cyan
>> Write-Host ""
>> 
>> function Test-GetTemplate {
>>     param(
>>         [string]$Name,
>>         [string]$Type
>>     )
>> 
>>     Write-Host "Testing $Name Template..." -ForegroundColor Yellow
>> 
>>     try {
>>         $template = Invoke-RestMethod -Uri "$baseUrl/templates/$Type" -Method Get
>> 
>>         if ($template.requestType -eq $Name -and $template.projectName -and $template.description) {
>>             Write-Host "  PASS - $Name template retrieved" -ForegroundColor Green
>>             Write-Host "  Request Type: $($template.requestType)" -ForegroundColor Gray
>>             Write-Host "  Project: $($template.projectName)" -ForegroundColor Gray
>>         }
>>         else {
>>             Write-Host "  FAIL - $Name template is incomplete or wrong" -ForegroundColor Red
>>         }
>>     }
>>     catch {
>>         Write-Host "  FAIL - $($_.Exception.Message)" -ForegroundColor Red
>>     }
>> 
>>     Write-Host ""
>> }
>> 
>> function Test-Analyze {
>>     param(
>>         [string]$Name,
>>         [string]$ExpectedAnalysisType,
>>         [hashtable]$Body
>>     )
>> 
>>     Write-Host "Testing $Name Analysis..." -ForegroundColor Yellow
>> 
>>     try {
>>         $result = Invoke-RestMethod `
>>             -Uri "$baseUrl/analyze" `
>>             -Method Post `
>>             -Body ($Body | ConvertTo-Json -Depth 10) `
>>             -ContentType "application/json"
>> 
>>         if (
>>             $result.analysisType -eq $ExpectedAnalysisType `
>>             -and $result.scenarioLabel `
>>             -and $result.confidenceScore -gt 0 `
>>             -and $result.estimatedTimeSaved `
>>             -and $result.bobWorkflow.Count -gt 0 `
>>             -and $result.recommendedNextBobPrompts.Count -gt 0 `
>>             -and $result.bobEvidenceChecklist.Count -gt 0
>>         ) {
>>             Write-Host "  PASS - $Name analysis completed" -ForegroundColor Green
>>             Write-Host "  Analysis Type: $($result.analysisType)" -ForegroundColor Gray
>>             Write-Host "  Scenario: $($result.scenarioLabel)" -ForegroundColor Gray
>>             Write-Host "  Confidence: $($result.confidenceScore)%" -ForegroundColor Gray
>>             Write-Host "  Time Saved: $($result.estimatedTimeSaved)" -ForegroundColor Gray
>>             Write-Host "  Bob Workflow Steps: $($result.bobWorkflow.Count)" -ForegroundColor Gray
>>             Write-Host "  Bob Prompts: $($result.recommendedNextBobPrompts.Count)" -ForegroundColor Gray
>>             Write-Host "  Bob Evidence Items: $($result.bobEvidenceChecklist.Count)" -ForegroundColor Gray
>>         }
>>         else {
>>             Write-Host "  FAIL - $Name analysis missing expected metadata" -ForegroundColor Red
>>         }
>>     }
>>     catch {
>>         Write-Host "  FAIL - $($_.Exception.Message)" -ForegroundColor Red
>>     }
>> 
>>     Write-Host ""
>> }
>> 
>> function Test-BadRequest {
>>     param(
>>         [string]$Name,
>>         [hashtable]$Body
>>     )
>> 
>>     Write-Host "Testing Validation - $Name..." -ForegroundColor Yellow
>> 
>>     try {
>>         Invoke-RestMethod `
>>             -Uri "$baseUrl/analyze" `
>>             -Method Post `
>>             -Body ($Body | ConvertTo-Json -Depth 10) `
>>             -ContentType "application/json"
>> 
>>         Write-Host "  FAIL - API should have rejected this request" -ForegroundColor Red
>>     }
>>     catch {
>>         $statusCode = $null
>> 
>>         if ($_.Exception.Response -ne $null) {
>>             $statusCode = [int]$_.Exception.Response.StatusCode
>>         }
>> 
>>         if ($statusCode -eq 400) {
>>             Write-Host "  PASS - Correctly rejected request with 400 Bad Request" -ForegroundColor Green
>>         }
>>         else {
>>             Write-Host "  FAIL - Unexpected error: $($_.Exception.Message)" -ForegroundColor Red
>>         }
>>     }
>> 
>>     Write-Host ""
>> }
>> 
>> # 1. Template tests
>> Test-GetTemplate -Name "Bug" -Type "bug"
>> Test-GetTemplate -Name "Feature" -Type "feature"
>> Test-GetTemplate -Name "Security" -Type "security"
>> Test-GetTemplate -Name "Performance" -Type "performance"
>> Test-GetTemplate -Name "Refactor" -Type "refactor"
>> 
>> # 2. Analysis tests
>> Test-Analyze `
>>     -Name "Bug" `
>>     -ExpectedAnalysisType "Bug Diagnosis" `
>>     -Body @{
>>         projectName = "Customer Portal"
>>         requestType = "Bug"
>>         techStack = ".NET 10, React, TypeScript, SQL Server"
>>         description = "The user profile avatar is uploaded successfully but disappears after refreshing the page."
>>         logs = "GET /api/auth/me returns user data without avatarUrl."
>>         repositoryNotes = "Frontend uses Profile.tsx. Backend uses AuthController and user profile endpoint."
>>     }
>> 
>> Test-Analyze `
>>     -Name "Feature" `
>>     -ExpectedAnalysisType "Feature Delivery Plan" `
>>     -Body @{
>>         projectName = "DevFlow Platform"
>>         requestType = "Feature"
>>         techStack = ".NET 10, React, TypeScript"
>>         description = "Add export buttons so users can download a Markdown report, JSON analysis, and copy a PR summary."
>>         logs = ""
>>         repositoryNotes = "Frontend has result tabs. Backend returns structured DevFlowResult."
>>     }
>> 
>> Test-Analyze `
>>     -Name "Security" `
>>     -ExpectedAnalysisType "Security Review" `
>>     -Body @{
>>         projectName = "Admin Dashboard"
>>         requestType = "Security"
>>         techStack = ".NET 10, React, JWT, SQL Server"
>>         description = "Review authentication flow and identify risks around JWT storage, protected routes, and API authorization."
>>         logs = "401 Unauthorized on /api/auth/me after page refresh."
>>         repositoryNotes = "Frontend uses localStorage token. Backend uses JWT bearer authentication."
>>     }
>> 
>> Test-Analyze `
>>     -Name "Performance" `
>>     -ExpectedAnalysisType "Performance Analysis" `
>>     -Body @{
>>         projectName = "Analytics Dashboard"
>>         requestType = "Performance"
>>         techStack = ".NET 10, React, SQL Server"
>>         description = "Dashboard loads slowly when fetching user statistics and chart data."
>>         logs = "GET /api/dashboard/stats takes 4.8 seconds."
>>         repositoryNotes = "Backend aggregates stats from multiple tables. Frontend renders charts after API response."
>>     }
>> 
>> Test-Analyze `
>>     -Name "Refactor" `
>>     -ExpectedAnalysisType "Refactor Strategy" `
>>     -Body @{
>>         projectName = "Architecture Cleanup"
>>         requestType = "Refactor"
>>         techStack = ".NET 10, React, TypeScript"
>>         description = "Improve code organization and separate business logic from controllers."
>>         logs = ""
>>         repositoryNotes = "Current controller contains business logic directly."
>>     }
>> 
>> # 3. Validation tests
>> Test-BadRequest `
>>     -Name "Missing Project Name" `
>>     -Body @{
>>         projectName = ""
>>         requestType = "Bug"
>>         techStack = ".NET"
>>         description = "Test description"
>>         logs = ""
>>         repositoryNotes = ""
>>     }
>> 
>> Test-BadRequest `
>>     -Name "Missing Description" `
>>     -Body @{
>>         projectName = "Test Project"
>>         requestType = "Bug"
>>         techStack = ".NET"
>>         description = ""
>>         logs = ""
>>         repositoryNotes = ""
>>     }
>> 
>> Write-Host "========================================" -ForegroundColor Cyan
>> Write-Host "Testing completed." -ForegroundColor Cyan
>> Write-Host "========================================" -ForegroundColor Cyan
========================================
BobGuard DevFlow - API Testing
========================================

Testing Bug Template...
  PASS - Bug template retrieved
  Request Type: Bug
  Project: Customer Portal

Testing Feature Template...
  PASS - Feature template retrieved
  Request Type: Feature
  Project: DevFlow Platform

Testing Security Template...
  PASS - Security template retrieved
  Request Type: Security
  Project: Admin Dashboard

Testing Performance Template...
  PASS - Performance template retrieved
  Request Type: Performance
  Project: Analytics Dashboard

Testing Refactor Template...
  PASS - Refactor template retrieved
  Request Type: Refactor
  Project: Architecture Cleanup

Testing Bug Analysis...
  PASS - Bug analysis completed
  Analysis Type: Bug Diagnosis
  Scenario: Profile persistence bug
  Confidence: 91%
  Time Saved: 2-4 hours saved
  Bob Workflow Steps: 3
  Bob Prompts: 2
  Bob Evidence Items: 6

Testing Feature Analysis...
  PASS - Feature analysis completed
  Analysis Type: Feature Delivery Plan
  Scenario: Export workflow feature
  Confidence: 89%
  Time Saved: 2-3 hours saved
  Bob Workflow Steps: 3
  Bob Prompts: 2
  Bob Evidence Items: 6

Testing Security Analysis...
  PASS - Security analysis completed
  Analysis Type: Security Review
  Scenario: JWT and protected route audit
  Confidence: 88%
  Time Saved: 3-5 hours saved
  Bob Workflow Steps: 3
  Bob Prompts: 2
  Bob Evidence Items: 6

Testing Performance Analysis...
  PASS - Performance analysis completed
  Analysis Type: Performance Analysis
  Scenario: Dashboard latency investigation
  Confidence: 86%
  Time Saved: 4-6 hours saved
  Bob Workflow Steps: 3
  Bob Prompts: 2
  Bob Evidence Items: 6

Testing Refactor Analysis...
  PASS - Refactor analysis completed
  Analysis Type: Refactor Strategy
  Scenario: Controller-to-service extraction
  Confidence: 87%
  Time Saved: 3-4 hours saved
  Bob Workflow Steps: 3
  Bob Prompts: 2
  Bob Evidence Items: 6

Testing Validation - Missing Project Name...
  PASS - Correctly rejected request with 400 Bad Request

Testing Validation - Missing Description...
  PASS - Correctly rejected request with 400 Bad Request

========================================
Testing completed.
========================================
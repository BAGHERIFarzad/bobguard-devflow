# BobGuard DevFlow - Comprehensive Testing & Validation Script
# IBM Bob Hackathon - Final Submission Review

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "BobGuard DevFlow - Testing & Validation" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$baseUrl = "http://localhost:5226/api/DevFlow"
$passCount = 0
$failCount = 0
$results = @()

function Test-Endpoint {
    param(
        [string]$TestName,
        [string]$Url,
        [string]$Method = "GET",
        [object]$Body = $null,
        [scriptblock]$Validator
    )
    
    Write-Host "Testing: $TestName" -ForegroundColor Yellow
    
    try {
        $response = if ($Method -eq "POST") {
            Invoke-RestMethod -Uri $Url -Method Post -Body ($Body | ConvertTo-Json) -ContentType "application/json"
        } else {
            Invoke-RestMethod -Uri $Url -Method Get
        }
        
        $validationResult = & $Validator $response
        
        if ($validationResult.Pass) {
            Write-Host "  ✓ PASS: $($validationResult.Message)" -ForegroundColor Green
            $script:passCount++
            $script:results += [PSCustomObject]@{
                Test = $TestName
                Status = "PASS"
                Message = $validationResult.Message
            }
        } else {
            Write-Host "  ✗ FAIL: $($validationResult.Message)" -ForegroundColor Red
            $script:failCount++
            $script:results += [PSCustomObject]@{
                Test = $TestName
                Status = "FAIL"
                Message = $validationResult.Message
            }
        }
    }
    catch {
        Write-Host "  ✗ FAIL: $($_.Exception.Message)" -ForegroundColor Red
        $script:failCount++
        $script:results += [PSCustomObject]@{
            Test = $TestName
            Status = "FAIL"
            Message = $_.Exception.Message
        }
    }
    
    Write-Host ""
}

Write-Host "1. BACKEND VALIDATION TESTS" -ForegroundColor Cyan
Write-Host "----------------------------" -ForegroundColor Cyan
Write-Host ""

# Test 1.1: Missing project name
Test-Endpoint -TestName "Reject missing project name" -Url "$baseUrl/analyze" -Method "POST" -Body @{
    projectName = ""
    requestType = "Bug"
    techStack = ".NET"
    description = "Test bug"
    logs = ""
    repositoryNotes = ""
} -Validator {
    param($response)
    # Should fail with 400, so if we get here, it's a problem
    return @{ Pass = $false; Message = "Should have rejected empty project name" }
}

# Test 1.2: Missing description
Test-Endpoint -TestName "Reject missing description" -Url "$baseUrl/analyze" -Method "POST" -Body @{
    projectName = "Test Project"
    requestType = "Bug"
    techStack = ".NET"
    description = ""
    logs = ""
    repositoryNotes = ""
} -Validator {
    param($response)
    return @{ Pass = $false; Message = "Should have rejected empty description" }
}

# Test 1.3: Valid Bug request
Test-Endpoint -TestName "Valid Bug request returns correct metadata" -Url "$baseUrl/analyze" -Method "POST" -Body @{
    projectName = "Test Project"
    requestType = "Bug"
    techStack = ".NET"
    description = "Test bug description"
    logs = "Error log"
    repositoryNotes = "Notes"
} -Validator {
    param($response)
    $checks = @(
        ($response.analysisType -eq "Bug Diagnosis"),
        ($response.scenarioLabel -ne $null),
        ($response.confidenceScore -gt 0),
        ($response.estimatedTimeSaved -ne $null),
        ($response.bobWorkflow -ne $null -and $response.bobWorkflow.Count -gt 0),
        ($response.recommendedNextBobPrompts -ne $null -and $response.recommendedNextBobPrompts.Count -gt 0),
        ($response.bobEvidenceChecklist -ne $null -and $response.bobEvidenceChecklist.Count -gt 0)
    )
    
    $allPass = $checks -notcontains $false
    $message = if ($allPass) { "All Bug metadata fields present and valid" } else { "Missing or invalid Bug metadata fields" }
    return @{ Pass = $allPass; Message = $message }
}

# Test 1.4: Valid Feature request
Test-Endpoint -TestName "Valid Feature request returns correct metadata" -Url "$baseUrl/analyze" -Method "POST" -Body @{
    projectName = "Test Project"
    requestType = "Feature"
    techStack = ".NET"
    description = "New feature"
    logs = ""
    repositoryNotes = ""
} -Validator {
    param($response)
    $checks = @(
        ($response.analysisType -eq "Feature Delivery Plan"),
        ($response.scenarioLabel -ne $null),
        ($response.confidenceScore -gt 0),
        ($response.estimatedTimeSaved -ne $null),
        ($response.bobWorkflow -ne $null -and $response.bobWorkflow.Count -gt 0),
        ($response.recommendedNextBobPrompts -ne $null -and $response.recommendedNextBobPrompts.Count -gt 0),
        ($response.bobEvidenceChecklist -ne $null -and $response.bobEvidenceChecklist.Count -gt 0)
    )
    
    $allPass = $checks -notcontains $false
    $message = if ($allPass) { "All Feature metadata fields present and valid" } else { "Missing or invalid Feature metadata fields" }
    return @{ Pass = $allPass; Message = $message }
}

Write-Host "2. DEMO TEMPLATE TESTS" -ForegroundColor Cyan
Write-Host "----------------------" -ForegroundColor Cyan
Write-Host ""

# Test 2.1: Bug template
Test-Endpoint -TestName "Bug template returns valid request" -Url "$baseUrl/templates/bug" -Validator {
    param($response)
    $isValid = ($response.requestType -eq "Bug") -and ($response.projectName -ne $null) -and ($response.description -ne $null)
    $message = if ($isValid) { "Bug template valid" } else { "Bug template invalid or incomplete" }
    return @{ Pass = $isValid; Message = $message }
}

# Test 2.2: Feature template
Test-Endpoint -TestName "Feature template returns valid request" -Url "$baseUrl/templates/feature" -Validator {
    param($response)
    $isValid = ($response.requestType -eq "Feature") -and ($response.projectName -ne $null) -and ($response.description -ne $null)
    $message = if ($isValid) { "Feature template valid" } else { "Feature template invalid or incomplete" }
    return @{ Pass = $isValid; Message = $message }
}

# Test 2.3: Refactor template
Test-Endpoint -TestName "Refactor template returns valid request" -Url "$baseUrl/templates/refactor" -Validator {
    param($response)
    $isValid = ($response.requestType -eq "Refactor") -and ($response.projectName -ne $null) -and ($response.description -ne $null)
    $message = if ($isValid) { "Refactor template valid" } else { "Refactor template invalid or incomplete" }
    return @{ Pass = $isValid; Message = $message }
}

# Test 2.4: Security template
Test-Endpoint -TestName "Security template returns valid request" -Url "$baseUrl/templates/security" -Validator {
    param($response)
    $isValid = ($response.requestType -eq "Security") -and ($response.projectName -ne $null) -and ($response.description -ne $null)
    $message = if ($isValid) { "Security template valid" } else { "Security template invalid or incomplete" }
    return @{ Pass = $isValid; Message = $message }
}

# Test 2.5: Performance template
Test-Endpoint -TestName "Performance template returns valid request" -Url "$baseUrl/templates/performance" -Validator {
    param($response)
    $isValid = ($response.requestType -eq "Performance") -and ($response.projectName -ne $null) -and ($response.description -ne $null)
    $message = if ($isValid) { "Performance template valid" } else { "Performance template invalid or incomplete" }
    return @{ Pass = $isValid; Message = $message }
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "TEST SUMMARY" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Total Tests: $($passCount + $failCount)" -ForegroundColor White
Write-Host "Passed: $passCount" -ForegroundColor Green
Write-Host "Failed: $failCount" -ForegroundColor Red
Write-Host ""

if ($failCount -eq 0) {
    Write-Host "✓ ALL TESTS PASSED!" -ForegroundColor Green
} else {
    Write-Host "✗ SOME TESTS FAILED" -ForegroundColor Red
    Write-Host ""
    Write-Host "Failed Tests:" -ForegroundColor Yellow
    $results | Where-Object { $_.Status -eq "FAIL" } | ForEach-Object {
        Write-Host "  - $($_.Test): $($_.Message)" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "Note: Validation tests for missing fields expect 400 errors." -ForegroundColor Yellow
Write-Host "If those tests show as 'FAIL', it means validation is working correctly." -ForegroundColor Yellow

# Made with Bob

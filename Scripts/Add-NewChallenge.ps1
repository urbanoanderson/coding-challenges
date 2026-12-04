[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$ChallengeName,

    [string]$ChallengeLink = '',

    [switch]$OpenFiles
)

$ErrorActionPreference = 'Stop'
$ChallengeName = $ChallengeName.Trim()
$ChallengeLink = $ChallengeLink.Trim()

if ($ChallengeName -notmatch '^[A-Za-z_][A-Za-z0-9_]*$') {
    throw "Challenge name must be a valid C# identifier containing only letters, numbers, or underscores."
}

$repositoryRoot = Split-Path -Parent $PSScriptRoot
$solutionsDirectory = Join-Path $repositoryRoot 'Solutions'
$solutionTemplate = Join-Path $solutionsDirectory 'TEMPLATE.cs'
$testsTemplate = Join-Path $solutionsDirectory 'TEMPLATE_Tests.cs'
$solutionPath = Join-Path $solutionsDirectory "$ChallengeName.cs"
$testsPath = Join-Path $solutionsDirectory "${ChallengeName}_Tests.cs"

foreach ($path in @($solutionTemplate, $testsTemplate)) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Template file not found: $path"
    }
}

foreach ($path in @($solutionPath, $testsPath)) {
    if (Test-Path -LiteralPath $path) {
        throw "Challenge file already exists: $path"
    }
}

$templateNamespace = 'CodingChallenges.Solutions.TEMPLATE'
$challengeNamespace = "CodingChallenges.Solutions.$ChallengeName"
$linkPlaceholder = '<LINK_FOR_THE_CHALLENGE_DESCRIPTION>'
$solutionContent = [System.IO.File]::ReadAllText($solutionTemplate)
$testsContent = [System.IO.File]::ReadAllText($testsTemplate)

if (-not $solutionContent.Contains($templateNamespace) -or -not $testsContent.Contains($templateNamespace)) {
    throw "The expected template namespace was not found."
}

$solutionContent = $solutionContent.Replace($templateNamespace, $challengeNamespace)
$testsContent = $testsContent.Replace($templateNamespace, $challengeNamespace)

if (-not [string]::IsNullOrWhiteSpace($ChallengeLink)) {
    if (-not $solutionContent.Contains($linkPlaceholder)) {
        throw "The challenge link placeholder was not found in the solution template."
    }

    $solutionContent = $solutionContent.Replace($linkPlaceholder, $ChallengeLink)
}

$utf8WithoutBom = New-Object System.Text.UTF8Encoding($false)
$createdFiles = @()

try {
    [System.IO.File]::WriteAllText($solutionPath, $solutionContent, $utf8WithoutBom)
    $createdFiles += $solutionPath
    [System.IO.File]::WriteAllText($testsPath, $testsContent, $utf8WithoutBom)
    $createdFiles += $testsPath
}
catch {
    foreach ($path in $createdFiles) {
        Remove-Item -LiteralPath $path -Force
    }

    throw
}

Write-Host "Created Solutions\$ChallengeName.cs"
Write-Host "Created Solutions\${ChallengeName}_Tests.cs"

if ($OpenFiles) {
    $codeCommand = Get-Command 'code' -ErrorAction SilentlyContinue

    if ($null -eq $codeCommand) {
        throw "The files were created, but the VS Code command-line tool 'code' was not found."
    }

    & $codeCommand.Source --reuse-window $solutionPath $testsPath

    if ($LASTEXITCODE -ne 0) {
        throw "The files were created, but VS Code could not open them."
    }
}

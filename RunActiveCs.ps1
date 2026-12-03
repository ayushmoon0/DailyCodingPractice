
param(
    [string]$SourceFile,
    [string]$ProjectDir
)

$ErrorActionPreference = "Stop"

try {
    # Resolve the selected file
    $SourceFile = (Resolve-Path $SourceFile).Path

    # Get class name
    $className = [System.IO.Path]::GetFileNameWithoutExtension($SourceFile)

    # Read source code
    $source = Get-Content $SourceFile -Raw

    # Detect namespace
    $namespaceMatch = [regex]::Match(
        $source,
        '(?m)^\s*namespace\s+([\w.]+)\s*[;{]'
    )

    if ($namespaceMatch.Success) {
        $startupObject = $namespaceMatch.Groups[1].Value + "." + $className
    }
    else {
        $startupObject = $className
    }

    # Find project
    $project = Get-ChildItem $ProjectDir -Filter "*.csproj" |
        Select-Object -First 1

    if (!$project) {
        throw "Project file not found!"
    }

    Write-Host "`n================================"
    Write-Host "CURRENT FILE: $SourceFile"
    Write-Host "STARTUP OBJECT: $startupObject"
    Write-Host "================================`n"

    # Force a fresh compilation
    dotnet build $project.FullName `
    --no-incremental `
    --verbosity quiet `
    "-p:StartupObject=$startupObject" `
    "-p:WarningLevel=0"

    if ($LASTEXITCODE -ne 0) {
        throw "Compilation failed!"
    }

    Write-Host "`nExecuting current program...`n"

    # Run the newly compiled output
    dotnet run --project $project.FullName `
        --no-build `
        --no-launch-profile

    if ($LASTEXITCODE -ne 0) {
        throw "Program execution failed!"
    }
}
catch {
    Write-Host $_.Exception.Message -ForegroundColor Red
}

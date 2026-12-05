$previousEnvironment = $env:ASPNETCORE_ENVIRONMENT
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$projectPath = Join-Path $PSScriptRoot '..\IMSystem.Web.csproj'
$exitCode = 0

try {
    dotnet run --project $projectPath --no-launch-profile -- --create-admin=true
    $exitCode = $LASTEXITCODE
}
finally {
    if ($null -eq $previousEnvironment) {
        Remove-Item Env:\ASPNETCORE_ENVIRONMENT -ErrorAction SilentlyContinue
    }
    else {
        $env:ASPNETCORE_ENVIRONMENT = $previousEnvironment
    }
}

if ($exitCode -ne 0) {
    exit $exitCode
}

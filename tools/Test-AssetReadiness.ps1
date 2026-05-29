$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$manifestPath = Join-Path $repoRoot "data\asset_manifest.json"

if (-not (Test-Path $manifestPath)) {
    throw "Asset manifest not found: $manifestPath"
}

$manifest = Get-Content $manifestPath -Raw | ConvertFrom-Json
$missingFinal = @()
$availableFinal = @()

Write-Output "Final art targets"
foreach ($target in $manifest.finalArtTargets) {
    $path = Join-Path $repoRoot $target.path
    if (Test-Path $path) {
        $availableFinal += $target
        Write-Output "  OK      $($target.label) -> $($target.path)"
    }
    else {
        $missingFinal += $target
        Write-Output "  MISSING $($target.label) -> $($target.path)"
    }
}

Write-Output ""
Write-Output "Fallback assets"
foreach ($fallback in $manifest.currentFallbacks) {
    $path = Join-Path $repoRoot $fallback.path
    if (Test-Path $path) {
        Write-Output "  OK      $($fallback.label) -> $($fallback.path)"
    }
    else {
        Write-Output "  MISSING $($fallback.label) -> $($fallback.path)"
    }
}

Write-Output ""
Write-Output "Final art imported: $($availableFinal.Count)/$($manifest.finalArtTargets.Count)"

if ($missingFinal.Count -gt 0) {
    Write-Output ""
    Write-Output "Next imports:"
    foreach ($target in $missingFinal) {
        Write-Output "  - $($target.label): $($target.source)"
    }
}

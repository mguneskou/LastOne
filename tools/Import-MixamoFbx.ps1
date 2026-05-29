param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("Hero", "EnemyWalker", "EnemyShooter")]
    [string]$Role,

    [Parameter(Mandatory = $true)]
    [string]$SourceFbx,

    [switch]$Convert
)

$ErrorActionPreference = "Stop"
$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

if (-not (Test-Path $SourceFbx)) {
    throw "Source FBX not found: $SourceFbx"
}

$targetRelative = switch ($Role) {
    "Hero" { "art\vendor\mixamo\Hero\Hero.fbx" }
    "EnemyWalker" { "art\vendor\mixamo\EnemyWalker\EnemyWalker.fbx" }
    "EnemyShooter" { "art\vendor\mixamo\EnemyShooter\EnemyShooter.fbx" }
}

$targetPath = Join-Path $repoRoot $targetRelative
New-Item -ItemType Directory -Force -Path (Split-Path -Parent $targetPath) | Out-Null
Copy-Item -Path $SourceFbx -Destination $targetPath -Force
Write-Output "Imported $Role -> $targetRelative"

if ($Convert) {
    & (Join-Path $PSScriptRoot "Convert-MixamoBatch.ps1")
}

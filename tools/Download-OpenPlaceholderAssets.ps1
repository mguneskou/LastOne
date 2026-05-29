$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

$downloads = @(
    @{
        Label = "Three.js Soldier animated glTF placeholder"
        Uri = "https://raw.githubusercontent.com/mrdoob/three.js/dev/examples/models/gltf/Soldier.glb"
        Out = "art\vendor\threejs\Soldier\Soldier.glb"
    },
    @{
        Label = "Three.js license"
        Uri = "https://raw.githubusercontent.com/mrdoob/three.js/dev/LICENSE"
        Out = "art\vendor\threejs\LICENSE"
    }
)

foreach ($download in $downloads) {
    $outPath = Join-Path $repoRoot $download.Out
    New-Item -ItemType Directory -Force -Path (Split-Path -Parent $outPath) | Out-Null

    if (Test-Path $outPath) {
        Write-Output "OK      $($download.Label) -> $($download.Out)"
        continue
    }

    Write-Output "GET     $($download.Label)"
    & curl.exe -L --fail --retry 3 --output $outPath $download.Uri
    if ($LASTEXITCODE -ne 0) {
        throw "Download failed: $($download.Uri)"
    }
    Write-Output "OK      $($download.Out)"
}

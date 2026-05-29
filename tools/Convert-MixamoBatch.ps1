param(
    [string]$BlenderExe = ""
)

$ErrorActionPreference = "Stop"
$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$converter = Join-Path $PSScriptRoot "Convert-MixamoFbxToGltf.ps1"

$jobs = @(
    @{
        Label = "Hero"
        Input = "art\vendor\mixamo\Hero\Hero.fbx"
        Output = "art\game\characters\hero.glb"
    },
    @{
        Label = "Walker Enemy"
        Input = "art\vendor\mixamo\EnemyWalker\EnemyWalker.fbx"
        Output = "art\game\characters\enemy_walker.glb"
    },
    @{
        Label = "Shooter Enemy"
        Input = "art\vendor\mixamo\EnemyShooter\EnemyShooter.fbx"
        Output = "art\game\characters\enemy_shooter.glb"
    }
)

$converted = 0
$missing = 0

foreach ($job in $jobs) {
    $inputPath = Join-Path $repoRoot $job.Input
    $outputPath = Join-Path $repoRoot $job.Output

    if (-not (Test-Path $inputPath)) {
        Write-Output "MISSING $($job.Label) source FBX -> $($job.Input)"
        $missing++
        continue
    }

    Write-Output "CONVERT $($job.Label)"
    if ([string]::IsNullOrWhiteSpace($BlenderExe)) {
        & $converter -InputFbx $inputPath -OutputGlb $outputPath
    }
    else {
        & $converter -InputFbx $inputPath -OutputGlb $outputPath -BlenderExe $BlenderExe
    }
    $converted++
}

Write-Output "Converted: $converted"
Write-Output "Missing source FBX files: $missing"

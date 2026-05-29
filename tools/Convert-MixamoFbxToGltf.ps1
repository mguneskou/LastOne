param(
    [Parameter(Mandatory = $true)]
    [string]$InputFbx,

    [Parameter(Mandatory = $true)]
    [string]$OutputGlb,

    [string]$BlenderExe = ""
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $InputFbx)) {
    throw "Input FBX not found: $InputFbx"
}

if ([string]::IsNullOrWhiteSpace($BlenderExe)) {
    $BlenderExe = Get-ChildItem "$env:LOCALAPPDATA\Blender" -Filter blender.exe -Recurse -ErrorAction SilentlyContinue |
        Select-Object -First 1 -ExpandProperty FullName
}

if ([string]::IsNullOrWhiteSpace($BlenderExe) -or -not (Test-Path $BlenderExe)) {
    throw "Blender executable not found. Extract portable Blender under %LOCALAPPDATA%\Blender or pass -BlenderExe."
}

$outputDirectory = Split-Path -Parent $OutputGlb
if (-not [string]::IsNullOrWhiteSpace($outputDirectory)) {
    New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null
}

$python = @"
import bpy
import sys

input_fbx = r'''$InputFbx'''
output_glb = r'''$OutputGlb'''

bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()
bpy.ops.import_scene.fbx(filepath=input_fbx, automatic_bone_orientation=True)

for obj in bpy.context.scene.objects:
    obj.select_set(True)

bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
bpy.ops.export_scene.gltf(
    filepath=output_glb,
    export_format='GLB',
    export_yup=True,
    export_apply=True,
    export_animations=True,
    export_skins=True,
    export_morph=True
)
"@

$tempScript = [System.IO.Path]::GetTempFileName() -replace "\.tmp$", ".py"
Set-Content -Path $tempScript -Value $python -Encoding UTF8
try {
    & $BlenderExe --background --python $tempScript
    if ($LASTEXITCODE -ne 0) {
        throw "Blender conversion failed with exit code $LASTEXITCODE"
    }
}
finally {
    Remove-Item $tempScript -ErrorAction SilentlyContinue
}

Write-Output "Converted: $OutputGlb"
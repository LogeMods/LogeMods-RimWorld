# Optional development build; not required for installing the mod.
# PowerShell 7 with Roslyn assemblies loaded/available (from Add-Type).
param([Parameter(Mandatory=$true)][string]$GameDirectory,
      [Parameter(Mandatory=$true)][string]$HarmonyDll,
      [string]$OutputDirectory = (Join-Path $PSScriptRoot 'build-output'))
$ErrorActionPreference='Stop'
# Explicit references to the game's included .NET10 assemblies; do not use host SDK defaults.
$paths=@('Assembly-CSharp.dll','System.Private.CoreLib.dll','System.Runtime.dll','System.Collections.dll','System.Reflection.dll','System.Reflection.Emit.dll','System.Reflection.Primitives.dll','System.Reflection.Emit.ILGeneration.dll','netstandard.dll','mscorlib.dll') | ForEach-Object {Join-Path $GameDirectory $_}
$paths+=@($HarmonyDll)
$refs=[System.Collections.Generic.List[Microsoft.CodeAnalysis.MetadataReference]]::new()
foreach($p in $paths) {
    if(!(Test-Path -LiteralPath $p)){throw "Missing reference: $p"}
    $refs.Add([Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile($p))
}
$options=[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new([Microsoft.CodeAnalysis.OutputKind]::DynamicallyLinkedLibrary).WithOptimizationLevel([Microsoft.CodeAnalysis.OptimizationLevel]::Release).WithGeneralDiagnosticOption([Microsoft.CodeAnalysis.ReportDiagnostic]::Error).WithDeterministic($true)
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
function Build($name,$sources) {
    $trees=[Microsoft.CodeAnalysis.SyntaxTree[]]@($sources | ForEach-Object {[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText([IO.File]::ReadAllText((Join-Path $PSScriptRoot $_)))})
    $comp=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create($name,$trees,$refs,$options)
    $ms=[IO.MemoryStream]::new()
    try {
        $result=$comp.Emit($ms)
        $result.Diagnostics | ForEach-Object ToString
        if(!$result.Success){throw 'Compilation failed'}
        [IO.File]::WriteAllBytes((Join-Path $OutputDirectory ($name+'.dll')),$ms.ToArray())
    } finally { $ms.Dispose() }
}
Build 'LogeMods.QuietTimeControls' @('QuietTimeControls.cs','RumbleRewriter.cs')
Build 'QA.QuietTimeControls' @('RumbleRewriter.cs','QA.cs')
[Reflection.Assembly]::LoadFrom($HarmonyDll)|Out-Null
$test=[Reflection.Assembly]::LoadFrom((Join-Path $OutputDirectory 'QA.QuietTimeControls.dll'))
$test.GetType('QuietTimeQA').GetMethod('Run').Invoke($null,@())

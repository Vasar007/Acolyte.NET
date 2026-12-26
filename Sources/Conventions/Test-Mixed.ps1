#Requires -Version 7.4
# Run from Test-Package.ps1 with a private feed and cache.
param([string] $Root, [string] $Version, [string] $Configuration)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$analyzers = "$PSScriptRoot/../Analyzers/Acolyte.CSharp.Analyzers.CodeFixes"
# Each package has its own release cycle, so the test always uses two different versions.
$analyzerVersion = '0.0.1-mixed'
dotnet pack $analyzers -c $Configuration -o "$Root/feed" "-p:MinVerVersionOverride=$analyzerVersion"
$folder = (New-Item -ItemType Directory -Path "$Root/Mixed").FullName
Set-Content "$folder/Directory.Build.props" @"
<Project>
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RestorePackagesPath>$Root/cache</RestorePackagesPath>
    <AcolyteCSharpLangVersion>12.0</AcolyteCSharpLangVersion>
    <AcolyteFSharpLangVersion>8.0</AcolyteFSharpLangVersion>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Acolyte.Conventions" Version="[$Version]" PrivateAssets="all" />
    <PackageReference Include="Acolyte.CSharp.Analyzers" Version="[$analyzerVersion]" PrivateAssets="all" />
  </ItemGroup>
</Project>
"@
Set-Content "$folder/Mixed.slnx" @'
<Solution>
  <Project Path="Numbers/Numbers.fsproj" />
  <Project Path="Runner/Runner.fsproj" />
  <Project Path="Client/Client.csproj" />
</Solution>
'@
foreach ($name in 'Numbers', 'Runner', 'Client') {
    New-Item -ItemType Directory -Path "$folder/$name" | Out-Null
}
Set-Content "$folder/Numbers/Numbers.fsproj" @'
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup><Compile Include="Numbers.fs" /></ItemGroup>
</Project>
'@
Set-Content "$folder/Numbers/Numbers.fs" @'
module Numbers
let answer unused = 42
'@
Set-Content "$folder/Runner/Runner.fsproj" @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType><WarnOn>3390</WarnOn></PropertyGroup>
  <ItemGroup><Compile Include="Program.fs" /></ItemGroup>
</Project>
'@
Set-Content "$folder/Runner/Program.fs" 'printfn "Ready"'
Set-Content "$folder/Client/Client.csproj" @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType></PropertyGroup>
  <ItemGroup><ProjectReference Include="../Numbers/Numbers.fsproj" /></ItemGroup>
</Project>
'@
Set-Content "$folder/Client/Program.cs" @'
var numbers = new System.Collections.Generic.List<int>
{
    Numbers.answer(0)
};
System.Console.WriteLine(numbers[0]);
'@
Set-Content "$folder/Client/.editorconfig" @'
root = true
[*.cs]
dotnet_diagnostic.ACO1001.severity = warning
'@
dotnet build "$folder/Mixed.slnx" -c $Configuration "-p:RestoreAdditionalProjectSources=$Root/feed" |
    Tee-Object -Variable output
foreach ($package in "Acolyte.Conventions/$Version", "Acolyte.CSharp.Analyzers/$analyzerVersion") {
    $id, $number = $package -split '/'
    $restored = "$package/$id.$number.nupkg".ToLowerInvariant()
    if ((Get-FileHash "$Root/feed/$id.$number.nupkg").Hash -ne (Get-FileHash "$Root/cache/$restored").Hash) {
        throw "The mixed solution did not use the local $id package."
    }
}
foreach ($rule in 'ACO1001', 'FS1182') {
    if (!($output -match $rule)) { throw "Missing $rule in mixed build." }
}
foreach ($name in 'Numbers', 'Runner', 'Client') {
    $project = (Get-Item "$folder/$name/*.*proj").FullName
    $state = dotnet msbuild $project "-p:Configuration=$Configuration" -getItem:EditorConfigFiles,Analyzer `
        -getProperty:LangVersion,AcolyteProfile,AnalysisMode,AnalysisModeReliability,WarnOn,EnablePackageValidation |
        ConvertFrom-Json
    $props = $state.Properties
    $profile = if ($name -eq 'Numbers') { 'Library' } else { 'Application' }
    if ($props.AcolyteProfile -ne $profile) { throw "Unexpected profile for $name." }
    if ($name -eq 'Client') {
        if ($props.LangVersion -ne '12.0' -or $props.AnalysisModeReliability -eq 'All') {
            throw 'C# application inherited library or F# settings.'
        }
    } else {
        $warnings = if ($name -eq 'Numbers') { '1182;3390' } else { '3390' }
        if ($props.LangVersion -ne '8.0' -or $props.WarnOn -ne $warnings -or
            ($state.Items.EditorConfigFiles.Filename -like 'Acolyte*') -or
            ($state.Items.Analyzer.Identity -match 'Acolyte.CSharp|Meziantou')) {
            throw "Unexpected F# settings for $name. $($props | ConvertTo-Json)"
        }
    }
}
Write-Output 'Passed mixed C# and F# package consumers'

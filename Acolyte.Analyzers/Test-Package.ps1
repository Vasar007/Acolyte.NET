#Requires -Version 7.4
param([ValidateSet('Debug', 'Release')] [string] $Configuration = 'Release')

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$id = 'Acolyte.Analyzers'
$base = [IO.Path]::GetFullPath("$PSScriptRoot/../obj")
if ([IO.Directory]::CreateDirectory($base).LinkType) { throw 'Expected a direct output directory.' }
$root = (New-Item -ItemType Directory -Path "$base/$([IO.Path]::GetRandomFileName())").FullName
$feed = "$root/feed"

function Test-Consumer {
    param([string] $Name, [string] $Package, [string] $Version, [string] $Rules)

    $folder = (New-Item -ItemType Directory -Path "$root/$Name").FullName
    Set-Content "$folder/$Name.csproj" @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ErrorLog>$folder/output.sarif</ErrorLog>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
  <ItemGroup>
    <InternalsVisibleTo Include="Example.Tests" />
    <PackageReference Include="$Package" Version="[$Version]" PrivateAssets="all" />
  </ItemGroup>
</Project>
"@
    Set-Content "$folder/Example.cs" @'
public class Example
{
    public System.DateTime Read() => System.DateTime.UtcNow;
}
public enum Color
{
    Red,
    Blue
}
'@
    Set-Content "$folder/.editorconfig" "root = true"
    Set-Content "$folder/.globalconfig" "is_global = true`n$Rules"
    dotnet build $folder -c $Configuration --source $feed "-p:RestorePackagesPath=$root/cache" -warnaserror
}

function Assert-DiagnosticSet([string] $Name, [string] $Expected) {
    $rows = (Get-Content "$root/$Name/output.sarif" -Raw | ConvertFrom-Json).runs[0].results
    $actual = ($rows | Where-Object { $_.ruleId -like 'ACO*' -and !$_.suppressionStates } |
        ForEach-Object { $_.ruleId } | Sort-Object) -join ','
    if ($actual -cne $Expected) { throw "$Name expected '$Expected', got '$actual'." }
}

try {
    Set-Content "$root/Directory.Packages.props" '<Project />'
    Set-Content "$root/Directory.Build.props" '<Project />'
    Set-Content "$root/Directory.Build.targets" '<Project />'
    dotnet test "$PSScriptRoot/$id.Tests" -c $Configuration -p:NuGetAuditMode=all
    dotnet pack "$PSScriptRoot/$id.CodeFixes" -c $Configuration --no-build -o $feed
    $package = Get-Item "$feed/$id.*.nupkg"
    $archive = [IO.Compression.ZipFile]::OpenRead($package.FullName)
    try {
        $reader = [IO.StreamReader]::new($archive.GetEntry("$id.nuspec").Open())
        try { $metadata = ([xml] $reader.ReadToEnd()).package.metadata } finally { $reader.Dispose() }
        $version = $metadata.version
        $expected = @("analyzers/dotnet/cs/$id.dll", "analyzers/dotnet/cs/$id.CodeFixes.dll")
        $dlls = @($archive.Entries.FullName -like '*.dll')
        if ($metadata.dependencies -or $metadata.developmentDependency -ne 'true' -or
            (Compare-Object $expected $dlls -CaseSensitive)) {
            throw 'Unexpected analyzer package contents.'
        }
    } finally {
        $archive.Dispose()
    }

    Test-Consumer -Name Library -Package $id -Version $version
    Assert-DiagnosticSet -Name Library -Expected 'ACO1001,ACO1002'
    $rules = @'
dotnet_diagnostic.ACO1001.severity = none
acolyte_test_assemblies = Custom.Checks
dotnet_diagnostic.ACO2002.severity = suggestion
dotnet_diagnostic.ACO2006.severity = suggestion
'@
    Test-Consumer -Name Custom -Package $id -Version $version -Rules $rules
    Assert-DiagnosticSet -Name Custom -Expected 'ACO2002,ACO2006'
    $list = 'acolyte_test_assemblies = Missing.Checks, Example.Tests'
    Test-Consumer -Name Listed -Package $id -Version $version -Rules $list
    Assert-DiagnosticSet -Name Listed -Expected 'ACO1001,ACO1002'
    dotnet pack "$root/Library" --no-build -c $Configuration -o $feed
    Test-Consumer -Name Downstream -Package Library -Version 1.0.0
    Assert-DiagnosticSet -Name Downstream -Expected ''
    foreach ($name in 'Library', 'Downstream') {
        $output = "$root/$name/bin/$Configuration/net10.0"
        if ((Get-Content "$output/$name.deps.json" -Raw).Contains($id) -or
            (Test-Path "$output/$id*.dll")) {
            throw "$id leaked into the runtime."
        }
    }
    Write-Output "Passed direct, configured and downstream checks for $id $version"
} finally {
    if ([IO.Path]::GetDirectoryName($root) -eq $base -and !(Get-Item -LiteralPath $root).LinkType) {
        Remove-Item -LiteralPath $root -Recurse -Force
    }
}

#Requires -Version 7.4
param([ValidateSet('Debug', 'Release')] [string] $Configuration = 'Release')

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$base = [IO.Path]::GetFullPath("$PSScriptRoot/../obj")
if ([IO.Directory]::CreateDirectory($base).LinkType) { throw 'Expected a direct output directory.' }
$root = (New-Item -ItemType Directory -Path "$base/$([IO.Path]::GetRandomFileName())").FullName
$id = 'Acolyte.SolutionDefaults'

function Read-Package([string] $Name) {
    $package = Get-Item "$root/feed/$Name.*.nupkg"
    $archive = [IO.Compression.ZipFile]::OpenRead($package.FullName)
    try {
        $reader = [IO.StreamReader]::new($archive.GetEntry("$Name.nuspec").Open())
        try { $manifest = [xml] $reader.ReadToEnd() } finally { $reader.Dispose() }
        return @{ Metadata = $manifest.package.metadata; Files = $archive.Entries.FullName }
    } finally {
        $archive.Dispose()
    }
}

function Test-Consumer {
    param(
        [string] $Name,
        [string] $Props,
        [string] $Project,
        [string] $Style,
        [hashtable] $Expected = @{},
        [string] $PackageId = $id,
        [string] $PackageVersion = $version,
        [string] $Configs = 'Acolyte',
        [switch] $NamespaceWarning
    )

    $dir = (New-Item -ItemType Directory -Path "$root/$Name").FullName
    $path = "$dir/$Name.csproj"
    Set-Content "$dir/Directory.Build.props" "<Project><PropertyGroup>$Props</PropertyGroup></Project>"
    Set-Content $path @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    $Project
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="$PackageId" Version="$PackageVersion" PrivateAssets="all" />
  </ItemGroup>
</Project>
"@
    Set-Content "$dir/.editorconfig" @"
root = true

[*.cs]
dotnet_diagnostic.IDE0161.severity = warning
dotnet_diagnostic.IDE0049.severity = warning
$Style
"@
    Set-Content "$dir/Point.cs" @'
namespace Sample
{
    public class Point
    {
        public int X { get; set; }
    }
}
'@
    dotnet build $path -c $Configuration --source "$root/feed" "-p:RestorePackagesPath=$root/cache" |
        Tee-Object -Variable output
    if ([bool] ($output -match 'IDE0161') -ne $NamespaceWarning.IsPresent) {
        throw "$Name had an unexpected result for IDE0161. $output"
    }

    $state = dotnet msbuild $path "-p:Configuration=$Configuration" -getItem:EditorConfigFiles `
        -getProperty:Nullable,LangVersion,EnforceCodeStyleInBuild,Deterministic | ConvertFrom-Json
    foreach ($key in $Expected.Keys) {
        if ($state.Properties.$key -ne $Expected[$key]) {
            throw "$Name expected $key = $($Expected[$key]), got $($state.Properties.$key)."
        }
    }
    $actual = ($state.Items.EditorConfigFiles.Filename -like 'Acolyte*') -join ','
    if ($actual -ne $Configs) { throw "$Name expected '$Configs', got '$actual'." }
    Write-Output "Passed $Name"
}

try {
    Set-Content "$root/Directory.Packages.props" '<Project />'
    Set-Content "$root/Directory.Build.targets" '<Project />'
    dotnet build $PSScriptRoot -c $Configuration
    dotnet pack $PSScriptRoot -c $Configuration --no-build -o "$root/feed"
    $package = Read-Package $id
    $version = $package.Metadata.version
    if ($package.Metadata.developmentDependency -ne 'true' -or $package.Metadata.dependencies) {
        throw 'Expected a development package with no dependencies.'
    }
    $assets = $package.Files -notmatch '^(_rels/|package/|\[Content_Types\])'
    $expected = @("$id.nuspec", 'AcolyteIcon.png', 'LICENSE', 'README.md', "build/$id.props",
        "build/$id.targets", 'build/Acolyte.globalconfig', 'build/Acolyte.Tests.globalconfig',
        'build/Acolyte.Analyzers.globalconfig', 'build/Acolyte.TestAnalyzers.globalconfig')
    if (Compare-Object $assets $expected -CaseSensitive) { throw "Unexpected package contents. $assets" }

    $language = '<AcolyteLangVersion>12.0</AcolyteLangVersion><AcolyteNullable>enable</AcolyteNullable>'
    Test-Consumer Library -Props $language -NamespaceWarning -Expected @{
        Nullable = 'enable'; LangVersion = '12.0'; EnforceCodeStyleInBuild = 'true'; Deterministic = 'true'
    }
    Test-Consumer LocalStyle -Style 'csharp_style_namespace_declarations = block_scoped' -Expected @{ Nullable = '' }
    $overrides = '<Nullable>disable</Nullable><LangVersion>11.0</LangVersion>' +
        '<EnforceCodeStyleInBuild>false</EnforceCodeStyleInBuild><Deterministic>false</Deterministic>'
    $explicit = @{ Nullable = 'disable'; LangVersion = '11.0'; EnforceCodeStyleInBuild = 'false'; Deterministic = 'false' }
    Test-Consumer Early -Props "$language$overrides" -Expected $explicit
    Test-Consumer Late -Props $language -Project $overrides -Expected $explicit
    Test-Consumer Legacy -Props $language -Project '<LangVersion>7.3</LangVersion>' -Expected @{ Nullable = ''; LangVersion = '7.3' }
    $disabled = '<AcolyteSolutionDefaultsEnabled>false</AcolyteSolutionDefaultsEnabled>'
    $sdk = @{ Nullable = ''; LangVersion = '14.0'; EnforceCodeStyleInBuild = 'false' }
    Test-Consumer Disabled -Project $disabled -Configs '' -Expected $sdk
    Test-Consumer DisabledEarly -Props "$language$disabled" -Configs '' -Expected $sdk

    $test = '<IsTestProject>true</IsTestProject>'
    Test-Consumer Tests -Project $test -NamespaceWarning -Configs 'Acolyte,Acolyte.Tests'
    $optOut = "$test<AcolyteTestDefaultsEnabled>false</AcolyteTestDefaultsEnabled>"
    Test-Consumer OptOut -Project $optOut -NamespaceWarning
    foreach ($name in 'Tests', 'OptOut') {
        $path = Join-Path -Path $root -ChildPath $name -AdditionalChildPath "$name.csproj"
        dotnet format style $path --no-restore --diagnostics IDE0049 --severity warn
        $expectedType = if ($name -eq 'Tests') { 'Int32' } else { 'int' }
        if (!(Select-String -Path "$root/$name/Point.cs" -Pattern "\b$expectedType X")) {
            throw "Unexpected type preference for $name. $(Get-Content "$root/$name/Point.cs")"
        }
    }

    $analyzerProfile = '<AcolyteAnalyzerProfileEnabled>true</AcolyteAnalyzerProfileEnabled>'
    Test-Consumer Profile -Project $analyzerProfile -NamespaceWarning -Configs 'Acolyte,Acolyte.Analyzers'
    Test-Consumer TestProfile -Project "$analyzerProfile$test" -NamespaceWarning `
        -Configs 'Acolyte,Acolyte.Tests,Acolyte.Analyzers,Acolyte.TestAnalyzers'
    Test-Consumer NoTestProfile -Project "$analyzerProfile$optOut" -NamespaceWarning -Configs 'Acolyte,Acolyte.Analyzers'

    dotnet build "$root/Library" -c $Configuration --no-restore
    dotnet pack "$root/Library" -c $Configuration --no-build -o "$root/feed"
    $library = (Read-Package Library).Metadata
    $dependencies = $library.dependencies.OuterXml
    $runtime = Get-Content "$root/Library/bin/$Configuration/net10.0/Library.deps.json" -Raw
    if ("$dependencies$runtime".Contains($id)) { throw "$id leaked into a consumer dependency." }
    Test-Consumer Downstream -PackageId Library -PackageVersion $library.version -Configs '' -Expected $sdk
    Write-Output "Passed repeat build and dependency checks for $id $version"
} finally {
    if ([IO.Path]::GetDirectoryName($root) -eq $base -and !(Get-Item -LiteralPath $root).LinkType) {
        Remove-Item -LiteralPath $root -Recurse -Force
    }
}

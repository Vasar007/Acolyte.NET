#Requires -Version 7.4
param([ValidateSet('Debug', 'Release')] [string] $Configuration = 'Release')

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$base = [IO.Path]::GetFullPath("$PSScriptRoot/../../obj")
if ([IO.Directory]::CreateDirectory($base).LinkType) { throw 'Expected a direct output directory.' }
$root = (New-Item -ItemType Directory -Path "$base/$([IO.Path]::GetRandomFileName())").FullName
$id = 'Acolyte.Conventions'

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
        [string] $Configs = 'Acolyte,Acolyte.CSharp.Analyzers',
        [switch] $NamespaceWarning,
        [switch] $AwaitWarning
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
        public void Move_ZeroOffset_KeepsPosition() => X += 0;
        public async System.Threading.Tasks.Task WaitAsync(System.Threading.Tasks.Task operation)
        {
            await operation;
        }
    }
}
'@
    dotnet build $path -c $Configuration --source "$root/feed" "-p:RestorePackagesPath=$root/cache" |
        Tee-Object -Variable output
    if ([bool] ($output -match 'IDE0161') -ne $NamespaceWarning.IsPresent) {
        throw "$Name had an unexpected result for IDE0161. $output"
    }
    if ([bool] ($output -match 'CA2007') -ne $AwaitWarning.IsPresent) {
        throw "$Name had an unexpected result for CA2007. $output"
    }
    if ($Name -in 'Library', 'Tests', 'SkipLayout' -and [bool] ($output -match 'CA1707') -ne ($Name -eq 'Library')) {
        throw "$Name had an unexpected result for CA1707. $output"
    }
    if ([bool] ($output -match 'CA1014') -ne ($Name -eq 'Audit')) {
        throw "$Name had an unexpected result for CA1014. $output"
    }

    $state = dotnet msbuild $path "-p:Configuration=$Configuration" -getItem:EditorConfigFiles `
        -getProperty:Nullable,LangVersion,EnforceCodeStyleInBuild,Deterministic,AcolyteProfile,AnalysisMode,AnalysisModeStyle,AnalysisModeReliability,AnalysisModeSecurity,AnalysisModePerformance,EnablePackageValidation,AnalysisModeUsage | ConvertFrom-Json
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
        'build/Acolyte.CSharp.Analyzers.globalconfig', 'build/Acolyte.TestAnalyzers.globalconfig',
        'build/Acolyte.TestLayout.globalconfig',
        'build/Acolyte.PackageValidation.targets', 'build/Acolyte.FSharp.targets', 'build/Acolyte.CSharp.targets',
        'buildMultiTargeting/Acolyte.Conventions.targets', 'build/Acolyte.Audit.globalconfig', 'PackageValidation.md',
        'tools/global.json')
    if (Compare-Object $assets $expected -CaseSensitive) { throw "Unexpected package contents. $assets" }

    $language = '<AcolyteCSharpLangVersion>12.0</AcolyteCSharpLangVersion><AcolyteNullable>enable</AcolyteNullable>'
    Test-Consumer Library -Props $language -NamespaceWarning -AwaitWarning -Expected @{
        AcolyteProfile = 'Library'; AnalysisMode = 'Recommended'; AnalysisModeReliability = 'All'; EnablePackageValidation = 'true'
        Nullable = 'enable'; LangVersion = '12.0'; EnforceCodeStyleInBuild = 'true'; Deterministic = 'true'
    }
    $template = "$root/cache/$($id.ToLowerInvariant())/$($version.ToLowerInvariant())/tools/global.json"
    if ((Get-FileHash $template).Hash -ne (Get-FileHash "$PSScriptRoot/../../global.json").Hash) {
        throw 'The SDK template differs from the repository settings.'
    }
    if (Test-Path "$root/Library/global.json") { throw 'The package wrote SDK settings into the consumer.' }
    Test-Consumer LocalStyle -Style 'csharp_style_namespace_declarations = block_scoped' -AwaitWarning -Expected @{ Nullable = '' }
    $overrides = '<Nullable>disable</Nullable><LangVersion>11.0</LangVersion>' +
        '<EnforceCodeStyleInBuild>false</EnforceCodeStyleInBuild><Deterministic>false</Deterministic>'
    $explicit = @{ Nullable = 'disable'; LangVersion = '11.0'; EnforceCodeStyleInBuild = 'false'; Deterministic = 'false' }
    Test-Consumer Early -Props "$language$overrides" -AwaitWarning -Expected $explicit
    Test-Consumer Late -Props $language -Project $overrides -AwaitWarning -Expected $explicit
    Test-Consumer Legacy -Props $language -Project '<LangVersion>7.3</LangVersion>' -AwaitWarning -Expected @{ Nullable = ''; LangVersion = '7.3' }
    $disabled = '<AcolyteConventionsEnabled>false</AcolyteConventionsEnabled>'
    $sdk = @{ Nullable = ''; LangVersion = '14.0'; EnforceCodeStyleInBuild = 'false' }
    Test-Consumer Disabled -Project $disabled -Configs '' -Expected $sdk
    Test-Consumer DisabledEarly -Props "$language$disabled" -Configs '' -Expected $sdk

    $test = '<IsTestProject>true</IsTestProject>'
    Test-Consumer Tests -Project $test -NamespaceWarning -Configs 'Acolyte,Acolyte.Tests,Acolyte.CSharp.Analyzers,Acolyte.TestAnalyzers,Acolyte.TestLayout'
    $skipLayout = "$test<AcolyteTestLayoutEnabled>false</AcolyteTestLayoutEnabled>"
    Test-Consumer SkipLayout -Project $skipLayout -NamespaceWarning -Configs 'Acolyte,Acolyte.Tests,Acolyte.CSharp.Analyzers,Acolyte.TestAnalyzers'
    $optOut = "$test<AcolyteTestConventionsEnabled>false</AcolyteTestConventionsEnabled>"
    Test-Consumer OptOut -Project $optOut -NamespaceWarning
    foreach ($name in 'Tests', 'OptOut') {
        $path = Join-Path -Path $root -ChildPath $name -AdditionalChildPath "$name.csproj"
        dotnet format style $path --no-restore --diagnostics IDE0049 --severity warn
        $expectedType = if ($name -eq 'Tests') { 'Int32' } else { 'int' }
        if (!(Select-String -Path "$root/$name/Point.cs" -Pattern "\b$expectedType X")) {
            throw "Unexpected type preference for $name. $(Get-Content "$root/$name/Point.cs")"
        }
    }

    Test-Consumer ProfileOff -Project '<AcolyteAnalyzerProfileEnabled>false</AcolyteAnalyzerProfileEnabled>' `
        -NamespaceWarning -AwaitWarning -Configs 'Acolyte'
    Test-Consumer Override -Project '<AnalysisModeReliability>None</AnalysisModeReliability>' -NamespaceWarning `
        -Expected @{ AnalysisModeReliability = 'None'; AnalysisModeSecurity = 'All' }
    Test-Consumer SdkMode -Project '<AnalysisMode>Default</AnalysisMode>' -NamespaceWarning `
        -Expected @{ AnalysisMode = 'Default'; AnalysisModeSecurity = '' }
    Test-Consumer Audit -Project '<AcolyteProfile>Audit</AcolyteProfile>' -NamespaceWarning -AwaitWarning `
        -Configs 'Acolyte,Acolyte.Audit,Acolyte.CSharp.Analyzers' -Expected @{ AnalysisMode = 'All' }

    dotnet build "$root/Library" -c $Configuration --no-restore
    dotnet pack "$root/Library" -c $Configuration --no-build -o "$root/feed"
    $library = (Read-Package Library).Metadata
    $dependencies = $library.dependencies.OuterXml
    $runtime = Get-Content "$root/Library/bin/$Configuration/net10.0/Library.deps.json" -Raw
    if ("$dependencies$runtime".Contains($id)) { throw "$id leaked into a consumer dependency." }
    Test-Consumer Downstream -PackageId Library -PackageVersion $library.version -Configs '' -Expected $sdk
    Write-Output "Passed repeat build and dependency checks for $id $version"
    & "$PSScriptRoot/Test-Mixed.ps1" -Root $root -Version $version -Configuration $Configuration
    & "$PSScriptRoot/Test-Validation.ps1" -Package (Get-Item "$root/feed/$id.*.nupkg").FullName
} finally {
    if ([IO.Path]::GetDirectoryName($root) -eq $base -and !(Get-Item -LiteralPath $root).LinkType) {
        Remove-Item -LiteralPath $root -Recurse -Force
    }
}

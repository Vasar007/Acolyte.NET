#Requires -Version 7.4
param([ValidateSet('Debug', 'Release')] [string] $Configuration = 'Release')

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$id = 'Acolyte.CSharp.Analyzers'
$base = [IO.Path]::GetFullPath("$PSScriptRoot/../../../obj")
if ([IO.Directory]::CreateDirectory($base).LinkType) { throw 'Expected a direct output directory.' }
$root = (New-Item -ItemType Directory -Path "$base/$([IO.Path]::GetRandomFileName())").FullName
$feed = "$root/feed"

function Test-Consumer {
    param([string] $Name, [string] $Package, [string] $Version, [string] $Rules,
          [switch] $CheckDependencies, [switch] $DisableDependencies, [switch] $Meziantou, [switch] $Shared)

    $folder = (New-Item -ItemType Directory -Path "$root/$Name").FullName
    Set-Content "$folder/$Name.csproj" @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ErrorLog>$folder/output.sarif</ErrorLog>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    $(if ($Meziantou) { '<AcolyteMeziantouEnabled>true</AcolyteMeziantouEnabled>' })
    $(if ($DisableDependencies) { '<AcolyteThirdPartyAnalyzersEnabled>false</AcolyteThirdPartyAnalyzersEnabled>' })
  </PropertyGroup>
  <ItemGroup>
    <InternalsVisibleTo Include="Example.Tests" />
    <PackageReference Include="$Package" Version="[$Version]" $(if (!$Shared) { 'PrivateAssets="all"' }) />
  </ItemGroup>
</Project>
"@
    Set-Content "$folder/Example.cs" @'
public class Example
{
    public System.DateTime Read() => System.DateTime.UtcNow;
    public bool Matches(string input)
    {
        if (input.Length == 0)
        {
            return false;
        };
        return input == "sample" || input.ToLower().StartsWith("sample");
    }
}
public enum Color
{
    Red,
    Blue
}
'@
    Set-Content "$folder/.editorconfig" "root = true"
    if ($CheckDependencies) {
        Set-Content "$folder/BannedSymbols.txt" 'P:System.DateTime.UtcNow;Use a time provider'
        Set-Content "$folder/PublicAPI.Shipped.txt" 'Old.Type'
        Set-Content "$folder/PublicAPI.Unshipped.txt" ''
        $Rules += @'
dotnet_diagnostic.RS0030.severity = suggestion
dotnet_diagnostic.RS0016.severity = suggestion
dotnet_diagnostic.RS0017.severity = suggestion
'@
    }
    Set-Content "$folder/.globalconfig" "is_global = true`n$Rules"
    dotnet build $folder -c $Configuration --source $feed "-p:RestorePackagesPath=$root/cache" -warnaserror
}

function Assert-DiagnosticSet([string] $Name, [string] $Expected) {
    $rows = (Get-Content "$root/$Name/output.sarif" -Raw | ConvertFrom-Json).runs[0].results
    $actual = ($rows | Where-Object { $_.ruleId -like 'ACO*' -and !$_.suppressionStates } |
        ForEach-Object { $_.ruleId } | Sort-Object) -join ','
    if ($actual -cne $Expected) { throw "$Name expected '$Expected', got '$actual'." }
}

function Assert-Dependencies([string] $Name, [switch] $Enabled, [string[]] $Style = @()) {
    $rows = (Get-Content "$root/$Name/output.sarif" -Raw | ConvertFrom-Json).runs[0].results
    $ids = @($rows | Where-Object { !$_.suppressionStates } | ForEach-Object { $_.ruleId })
    if ($Enabled) {
        foreach ($rule in 'RS0030', 'RS0017') {
            if (@($ids -eq $rule).Count -ne 1) { throw "$Name expected one $rule, got $ids." }
        }
        $actual = @($ids -like 'MA*')
        if (!!$Style -ne !!$actual -or @($Style | Where-Object { $_ -notin $actual })) {
            throw "$Name expected '$Style' from Meziantou, got '$actual'."
        }
    } elseif ($ids -match '^(MA|RS)\d+') {
        throw "$Name has unexpected third-party diagnostics: $ids."
    }
}

try {
    Set-Content "$root/Directory.Packages.props" '<Project />'
    Set-Content "$root/Directory.Build.props" '<Project />'
    Set-Content "$root/Directory.Build.targets" '<Project />'
    dotnet test "$PSScriptRoot/../../Tests/$id.Tests" -c $Configuration -p:NuGetAuditMode=all
    dotnet pack "$PSScriptRoot/../$id.CodeFixes" -c $Configuration --no-build -o $feed
    $package = Get-Item "$feed/$id.*.nupkg"
    $archive = [IO.Compression.ZipFile]::OpenRead($package.FullName)
    try {
        $reader = [IO.StreamReader]::new($archive.GetEntry("$id.nuspec").Open())
        try { $metadata = ([xml] $reader.ReadToEnd()).package.metadata } finally { $reader.Dispose() }
        $version = $metadata.version
        $expected = @("analyzers/dotnet/cs/$id.dll", "analyzers/dotnet/cs/$id.CodeFixes.dll")
        $dlls = @($archive.Entries.FullName -like '*.dll')
        $dependencies = $metadata.dependencies.group.dependency
        $tools = @('Meziantou.Analyzer', 'Microsoft.CodeAnalysis.BannedApiAnalyzers',
                   'Microsoft.CodeAnalysis.PublicApiAnalyzers')
        if ((Compare-Object $tools $dependencies.id -CaseSensitive) -or $metadata.developmentDependency -ne 'true' -or
            (Compare-Object $expected $dlls -CaseSensitive)) {
            throw 'Unexpected analyzer package contents.'
        }
    } finally {
        $archive.Dispose()
    }

    # Keep test restores local so an external feed cannot substitute a published package.
    $assets = Get-Content "$PSScriptRoot/../$id.CodeFixes/obj/project.assets.json" -Raw | ConvertFrom-Json -AsHashtable
    foreach ($dependency in $dependencies) {
        $path = $assets.libraries["$($dependency.id)/$($dependency.version)"].path
        if (!$path) { throw "Missing dependency $($dependency.id)." }
        $files = foreach ($source in $assets.packageFolders.Keys) {
            Get-ChildItem "$source/$path/*.nupkg" -ErrorAction SilentlyContinue
        }
        Copy-Item -LiteralPath @($files)[0].FullName -Destination $feed
    }

    Test-Consumer -Name Library -Package $id -Version $version
    Assert-DiagnosticSet -Name Library -Expected 'ACO1001,ACO1002'
    Test-Consumer -Name Enabled -Package $id -Version $version -CheckDependencies
    Assert-Dependencies Enabled -Enabled
    $style = 'MA0006', 'MA0011', 'MA0037', 'MA0074'
    $rules = ($style | ForEach-Object { "dotnet_diagnostic.$_.severity = suggestion" }) -join "`n"
    Test-Consumer -Name Meziantou -Package $id -Version $version -Rules "$rules`n" -CheckDependencies -Meziantou
    Assert-Dependencies Meziantou -Enabled -Style $style
    $tool = Get-Item "$root/cache/meziantou.analyzer/*/configuration/default.editorconfig"
    $config = Get-Content "$PSScriptRoot/build/Acolyte.Meziantou.globalconfig"
    foreach ($match in Select-String -LiteralPath $tool.FullName -Pattern '(MA\d+)\.severity = error') {
        $rule = $match.Matches[0].Groups[1].Value
        if (!($config -match "$rule\.severity = (warning|suggestion|none)")) { throw "$rule is still an error." }
    }
    Test-Consumer -Name Disabled -Package $id -Version $version -CheckDependencies -DisableDependencies
    Assert-Dependencies Disabled
    Assert-DiagnosticSet -Name Disabled -Expected 'ACO1001,ACO1002'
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
    Test-Consumer -Name Downstream -Package Library -Version 1.0.0 -CheckDependencies
    Assert-DiagnosticSet -Name Downstream -Expected ''
    Assert-Dependencies Downstream
    # Without PrivateAssets, the rules reach dependent projects. The third-party tools must stay off there.
    Test-Consumer -Name Shared -Package $id -Version $version -Shared
    # NuGet accepts a prerelease dependency only in a prerelease.
    dotnet pack "$root/Shared" --no-build -c $Configuration -o $feed -p:PackageVersion=1.0.0-shared
    Test-Consumer -Name Dependent -Package Shared -Version 1.0.0-shared
    Assert-DiagnosticSet -Name Dependent -Expected 'ACO1001,ACO1002'
    Assert-Dependencies Dependent
    foreach ($name in 'Library', 'Downstream') {
        $output = "$root/$name/bin/$Configuration/net10.0"
        foreach ($tool in @($id) + $tools) {
            if ((Get-Content "$output/$name.deps.json" -Raw).Contains($tool) -or
                (Test-Path "$output/$tool*.dll")) {
                throw "$tool leaked into the runtime."
            }
        }
    }
    Write-Output "Passed direct, configured and downstream checks for $id $version"
} finally {
    if ([IO.Path]::GetDirectoryName($root) -eq $base -and !(Get-Item -LiteralPath $root).LinkType) {
        Remove-Item -LiteralPath $root -Recurse -Force
    }
}

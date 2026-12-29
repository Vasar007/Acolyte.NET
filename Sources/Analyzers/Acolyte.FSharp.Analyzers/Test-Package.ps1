#Requires -Version 7.4
param([ValidateSet('Debug', 'Release')] [string] $Configuration = 'Release')

$ErrorActionPreference = 'Stop'
$root = [IO.Directory]::CreateTempSubdirectory('Acolyte FSharp ').FullName
$project = "$root/Example.fsproj"
$path = $env:PATH

function Test-Build([string[]] $Options, [string] $Expected, [switch] $ShouldFail, [string[]] $Messages) {
    $PSNativeCommandUseErrorActionPreference = $false
    $log = dotnet msbuild $project "-p:Configuration=$Configuration" -t:Build -clp:NoSummary @Options 2>&1 | Out-String
    $ids = ([regex]::Matches($log, '(?:warning|error) (ACO\d{4}):') |
        ForEach-Object { $_.Groups[1].Value } | Sort-Object) -join ','
    if (($LASTEXITCODE -ne 0) -ne $ShouldFail.IsPresent -or $ids -ne $Expected) {
        throw "Expected $Expected, got $ids. $log"
    }
    foreach ($message in $Messages) {
        if ([regex]::Matches($log, [regex]::Escape($message)).Count -ne 1) { throw "Expected '$message' once in $log" }
    }
}

try {
    $PSNativeCommandUseErrorActionPreference = $true
    dotnet pack $PSScriptRoot -c $Configuration -o "$root/feed"
    $archive = Get-Item "$root/feed/Acolyte.FSharp.Analyzers.*.nupkg"
    $version = $archive.BaseName.Substring('Acolyte.FSharp.Analyzers.'.Length)
    Set-Content $project @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RestorePackagesPath>$root/cache</RestorePackagesPath>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="Contract.fsi" Condition="Exists('Contract.fsi')" />
    <Compile Include="Contract.fs" Condition="Exists('Contract.fs')" />
    <Compile Include="`$(ToolFile)" Condition="'`$(ToolFile)' != ''" />
    <Compile Include="Example.fs" />
    <PackageReference Include="Acolyte.FSharp.Analyzers" Version="[$version]" PrivateAssets="all" />
  </ItemGroup>
</Project>
"@
    Set-Content "$root/Example.fs" @'
namespace Xunit

type FactAttribute() =
    inherit System.Attribute()

module Sample =
    open System
    [<assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Example.Tests")>]
    do ()

    // first
    // second
    // third
    // fourth
    // fifth
    type Link = { HomeUrl : string }
    type Page() =
        member _.HomeUri = "example"
        member _.ItemUrl with get (index: int) = string index
    type Clock = DateTimeOffset
    let now = Clock.UtcNow
    let property = nameof DateTime.UtcNow
    let other sut = sut + 1

    [<Fact>]
    let parameter sut = other sut

    [<Fact>]
    let example () =
        let sut = 1
        other sut
'@
    dotnet restore $project --source "$root/feed"
    # Nested commands must use the host of the build. A broken dotnet comes first on PATH.
    Set-Alias dotnet (Get-Command dotnet -CommandType Application -TotalCount 1).Source
    $folder = (New-Item -ItemType Directory -Path "$root/broken").FullName
    if ($IsWindows) {
        Set-Content "$folder/dotnet.cmd" '@exit /b 99'
    } else {
        Set-Content "$folder/dotnet" "#!/bin/sh`nexit 99"
        chmod +x "$folder/dotnet"
    }
    $env:PATH = $folder + [IO.Path]::PathSeparator + $path
    $all = 'ACO1002,ACO1004,ACO2005,ACO2005,ACO2006,ACO3002,ACO3002'
    Test-Build @() $all
    Test-Build @() ''
    Test-Build @('-p:AcolyteTestAssemblies=Example.Checks', '-p:AcolyteSeverityACO1004=none') 'ACO2005,ACO2005,ACO2006,ACO3002,ACO3002'
    Test-Build @('-p:TreatWarningsAsErrors=true') $all -ShouldFail
    Test-Build @('-p:TreatWarningsAsErrors=true', '-p:NoWarn=aco1002%3BACO1004%3BACO2005%3BACO2006%3BACO3002') ''
    $mixed = @('-p:TreatWarningsAsErrors=true', '-p:NoWarn=ACO1004%3B%0A  ACO2005',
               '-p:WarningsNotAsErrors=ACO1002%3Baco2006%3BACO3002')
    Test-Build $mixed 'ACO1002,ACO2006,ACO3002,ACO3002' -Messages 'Docs/Rules/FSharp/ACO2006.md)'
    Test-Build ($mixed + '-p:AcolyteSeverityACO1004=error') 'ACO1002,ACO1004,ACO2006,ACO3002,ACO3002' -ShouldFail
    foreach ($attempt in 1, 2) {
        Test-Build @('-p:AcolyteSeverityACO2006=error') $all -ShouldFail
    }
    Test-Build @('-p:AcolyteFSharpAnalyzersEnabled=false') ''
    Test-Build @('-p:RunAnalyzers=false') ''
    Set-Content "$root/Example.fs" @'
module Example
open System
type Link = { HomeUrl : Uri }
type DateTime = static member UtcNow = 42
let local = DateTime.UtcNow
let parse (argv: string array) =
    match argv with
    | [| path |] -> path.Length
    | _ -> 1
let now (clock: TimeProvider) = clock.GetUtcNow()
let lines = """
// first
// second
// third
// fourth
"""
'@
    Test-Build @('-p:TreatWarningsAsErrors=true') ''
    # A signature decides which links callers can see. Both files can contain long comments.
    $comment = "// license server`n// second`n// third`n// fourth"
    $license = "// Copyright (c) Example`n// Licensed under the MIT license.`n//`n// See LICENSE."
    Set-Content "$root/Contract.fsi" @"
$license
module Contract
$comment
type Page = { HomeUrl : string }
[<AbstractClass>]
type Source =
    new : unit -> Source
    abstract ItemUrl : string
"@
    Set-Content "$root/Contract.fs" @"
(* build team *)
#nowarn "40"
$license

$comment
module Contract
type Page = { HomeUrl : string }
type Hidden = { InnerUrl : string }
[<AbstractClass>]
type Source() =
    abstract ItemUrl : string
    member _.HiddenUrl = { InnerUrl = "example" }.InnerUrl
"@
    Test-Build @() 'ACO1004,ACO1004,ACO2005,ACO2005' -Messages 'Contract.fsi(9,1): warning ACO1004',
        'Contract.fs(11,1): warning ACO1004', "Contract.fsi(10,15): warning ACO2005: Consider using Uri for 'HomeUrl'",
        "Contract.fsi(14,14): warning ACO2005: Consider using Uri for 'ItemUrl'"
    Remove-Item "$root/Contract.fsi"
    Test-Build @() 'ACO1004,ACO2005,ACO2005,ACO2005,ACO2005' -Messages "for 'HomeUrl'", "for 'ItemUrl'",
        "for 'InnerUrl'", "for 'HiddenUrl'"
    Remove-Item "$root/Contract.fs"
    # A build tool writes this file. The same content of the author gives reports.
    $generated = "obj/$Configuration/net10.0/Tool.fs"
    Set-Content "$root/$generated" @"
$comment
module Tool
type Link = { ToolUrl : string }
let now () = System.DateTime.UtcNow
"@
    Copy-Item "$root/$generated" $root
    Test-Build @("-p:ToolFile=$generated", '-p:TreatWarningsAsErrors=true') ''
    Test-Build @('-p:ToolFile=Tool.fs') 'ACO1004,ACO2005,ACO2006'
    if ($IsLinux) {
        # A link gives the project a second path. Another case gives another folder.
        New-Item -ItemType SymbolicLink -Path "$root/link" -Target $root | Out-Null
        $real, $project = $project, "$root/link/Example.fsproj"
        Test-Build @("-p:ToolFile=$root/link/$generated", '-p:TreatWarningsAsErrors=true') ''
        $project = $real
        [IO.Directory]::Delete("$root/link")
        $author = $generated.Replace('obj/', 'Obj/')
        New-Item -ItemType Directory -Path (Split-Path "$root/$author") | Out-Null
        Move-Item "$root/Tool.fs" "$root/$author"
        Test-Build @("-p:ToolFile=$author") 'ACO1004,ACO2005,ACO2006'
    }
    dotnet pack $project -c $Configuration -o "$root/feed" --no-restore
    $package = [IO.Compression.ZipFile]::OpenRead((Get-Item "$root/feed/Example.*.nupkg").FullName)
    try {
        $reader = [IO.StreamReader]::new($package.GetEntry('Example.nuspec').Open())
        try { $spec = $reader.ReadToEnd() } finally { $reader.Dispose() }
        if ($spec -match 'Acolyte\.' -or ($package.Entries.Name -like 'Acolyte*.dll') -or
            (Get-ChildItem "$root/bin" -Filter 'Acolyte*.dll' -Recurse)) {
            throw 'The development package leaked into the application.'
        }
    } finally { $package.Dispose() }
    Write-Output 'Passed F# diagnostics, overrides, incremental builds and package isolation.'
} finally {
    $env:PATH = $path
    if ([IO.Path]::GetDirectoryName($root) -eq [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetTempPath()) -and
        !(Get-Item -LiteralPath $root).LinkType) {
        Remove-Item -LiteralPath $root -Recurse -Force
    }
}

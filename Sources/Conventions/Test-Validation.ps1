#Requires -Version 7.4
param([Parameter(Mandatory)] [string] $Package)

$ErrorActionPreference = 'Stop'
$root = [IO.Directory]::CreateTempSubdirectory('acolyte-validation-').FullName
$path = $env:PATH

function Invoke-PackCheck([string[]] $Options, [string[]] $Expected, [switch] $ShouldFail) {
    $PSNativeCommandUseErrorActionPreference = $false
    $log = dotnet pack "$root/My Library/Example.csproj" -c Release -o "$root/feed" @Options 2>&1 | Out-String
    if (($LASTEXITCODE -ne 0) -ne $ShouldFail.IsPresent) { throw $log }
    if (Get-ChildItem "$root/My Library/obj/clients" -Force -ErrorAction SilentlyContinue) {
        throw 'A pack check left a client workspace behind.'
    }
    foreach ($message in $Expected) {
        if (!$log.Contains($message)) { throw "Expected $message in $log" }
    }
}

try {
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
    $file = Get-Item -LiteralPath $Package
    $version = $file.BaseName.Substring('Acolyte.Conventions.'.Length)
    foreach ($name in 'feed', 'My Library', 'First Client', 'Second') {
        New-Item -ItemType Directory -Path "$root/$name" | Out-Null
    }
    Copy-Item -LiteralPath $file.FullName -Destination "$root/feed"
    Set-Content "$root/NuGet.Config" @'
<configuration>
  <packageSources><clear /><add key="local" value="feed" /></packageSources>
</configuration>
'@
    Set-Content "$root/My Library/Example.csproj" @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <PackageId>Other.Sample</PackageId>
    <PackageVersion>1.0.0-beta.1+local</PackageVersion>
    <RestorePackagesPath>../cache</RestorePackagesPath>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Acolyte.Conventions" Version="$(TestVersion)" PrivateAssets="all" />
    <AcolytePackageConsumer Include="../First Client/App.csproj;../Second/App.fsproj" />
  </ItemGroup>
</Project>
'@
    foreach ($extension in 'cs', 'fs') {
        $client = if ($extension -eq 'cs') { 'First Client' } else { 'Second' }
        Set-Content "$root/$client/NuGet.Config" '<configuration><packageSources><clear /></packageSources></configuration>'
        Set-Content "$root/$client/App.${extension}proj" @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>Exe</OutputType>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="Program.fs" Condition="'$(MSBuildProjectExtension)' == '.fsproj'" />
    <PackageReference Include="$(AcolytePackageId)" Version="[$(AcolytePackageVersion)]" />
  </ItemGroup>
</Project>
'@
    }
    # Clients can read files beside the project.
    Set-Content "$root/First Client/expected.txt" '42'
    Set-Content "$root/Second/expected.txt" '42'
    Set-Content "$root/First Client/Program.cs" @'
System.Console.WriteLine("C# result " + Example.Value());
return Example.Value() == int.Parse(System.IO.File.ReadAllText("expected.txt")) ? 0 : 1;
'@
    Set-Content "$root/Second/Program.fs" @'
printfn "F# result %d" (Example.Value())
exit (if Example.Value() = int (System.IO.File.ReadAllText "expected.txt") then 0 else 1)
'@
    $options = @("-p:TestVersion=$version")
    $library = "$root/My Library/Example.cs"
    Set-Content $library 'public static class Example { public static int Value() => 42; }'
    Invoke-PackCheck $options @('C# result 42', 'F# result 42')

    # Reuse the version to catch stale packages. A signature comparison alone cannot detect this change.
    Set-Content $library 'public static class Example { public static int Value() => 43; }'
    Invoke-PackCheck $options @('C# result 43') -ShouldFail
    Invoke-PackCheck ($options + '-p:AcolytePackageConsumersEnabled=false') @()

    # The API check must still run when client execution is disabled.
    Set-Content $library 'public static class Example { }'
    $baseline = $options + @('-p:AcolytePackageConsumersEnabled=false', '-p:PackageVersion=1.1.0',
                              '-p:PackageValidationBaselineVersion=1.0.0-beta.1')
    Invoke-PackCheck $baseline @('Set EnablePackageValidation=true') -ShouldFail
    Invoke-PackCheck ($baseline + '-p:EnablePackageValidation=true') @('CP0002') -ShouldFail
    Invoke-PackCheck ($baseline + '-p:EnablePackageValidation=false') @()
    $project = "$root/My Library/Example.csproj"
    (Get-Content $project -Raw).Replace('<TargetFramework>net10.0</TargetFramework>',
        '<TargetFrameworks>net10.0;net10.0-windows</TargetFrameworks>') | Set-Content $project
    Set-Content $library 'public static class Example { public static int Value() => 42; }'
    Invoke-PackCheck $options @('C# result 42', 'F# result 42')
    Write-Output 'Package API and consumer checks passed.'
} finally {
    $env:PATH = $path
    Remove-Item -LiteralPath $root -Recurse -Force
}

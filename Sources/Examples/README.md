# Run the console example

The example filters strings, finds the distance between two values and collects errors from several tasks.
The example consumes a NuGet package. To try the current source before release, use .NET SDK 10.0.405 or a later stable .NET 10 SDK and PowerShell from the repository root.
Use an empty output folder so that the version comes from one local build.

```powershell
dotnet pack Sources/Acolyte.NET.slnx -c Release -o artifacts
$version = (Get-Item artifacts/Acolyte.NET.*.nupkg).BaseName.Substring('Acolyte.NET.'.Length)
$example = 'Sources/Examples/Acolyte.Examples.ConsoleApp'
dotnet build $example -c Release "-p:AcolyteNETPackageVersion=$version" "-p:RestoreAdditionalProjectSources=$PWD/artifacts"
dotnet run --project $example -c Release --no-build
```

Look for `Distance between min and max: 14.` The three task errors are intentional.
[Program.cs](Acolyte.Examples.ConsoleApp/Program.cs) starts the failing tasks.
[Samples.cs](Acolyte.Examples.ConsoleApp/Samples.cs) collects their exceptions and prints them.
In an interactive console, press a key to exit. With redirected input, the program exits on its own.

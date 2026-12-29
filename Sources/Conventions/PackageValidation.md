# Check a NuGet package

Install `Acolyte.Conventions` with `PrivateAssets="all"` in the project that builds the package.
For a packable library, the .NET SDK checks the package when you run `dotnet pack`.
It compares the assemblies across target frameworks. To check changes since a release,
set both properties in the project or in `Directory.Build.props` before restore.

```xml
<PropertyGroup>
  <EnablePackageValidation>true</EnablePackageValidation>
  <PackageValidationBaselineVersion>2.0.0</PackageValidationBaselineVersion>
</PropertyGroup>
```

Use a version available on your feed. Restore needs the explicit switch to download
that package because it skips targets from NuGet packages. For a local baseline, set
`PackageValidationBaselinePath` to an existing package file instead.

## Test client code

A change can break an existing call or return the wrong value without removing any method.
Use a trusted console project to check calls that matter to your users. Keep it outside the
library folder. Target a single runnable framework. Keep the version in the package file name.
The client check does not support `OutputFileNamesWithoutVersion=true`.
Add each client to the producer project.

```xml
<ItemGroup>
  <AcolytePackageConsumer Include="../Client/Client.csproj" />
  <AcolytePackageConsumer Include="../OtherClient/OtherClient.fsproj" />
</ItemGroup>
```

In each client, reference the package under test. If the repository manages package
versions centrally, disable central management for this dedicated client.

```xml
<PropertyGroup>
  <ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>
</PropertyGroup>
<ItemGroup>
  <PackageReference Include="$(AcolytePackageId)" Version="[$(AcolytePackageVersion)]" />
</ItemGroup>
```

Write the calls in the client and return a nonzero exit code on failure. Run
`dotnet pack` on the producer. Each client restores into a fresh folder using its
configured sources and the pack output directory. With package source mapping,
allow the local feed to supply the package. The check compares the restored archive
with the pack output before it builds and runs the client. The client starts in
its project folder, so a `global.json` there must allow the SDK of the build.
A mismatch, a build error or a nonzero exit code fails the pack command.

Set `AcolytePackageConsumersEnabled=false` to skip the clients. Set
`EnablePackageValidation=false` to skip SDK checks. These switches work independently.
No client runs unless you declare one.

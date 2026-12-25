# Package tests

These two console programs call Acolyte.NET as a user does. The build compiles and runs them with the new packages.
They restore packages instead of the library projects, so the solution does not contain them. They never become a package.

They use only the API of the version in the [example properties](../../../Acolyte.Examples/Directory.Build.props).
If a program compiles with that version but not with the new packages, the change breaks source code of users.
`Compatibility` in the C# program holds calls that a new overload or interface can break.
Each program prints the failed checks and returns their number.

```powershell
dotnet run --project Acolyte.NET/Tests/Acolyte.PackageTests/CSharp -c Release
dotnet run --project Acolyte.NET/Tests/Acolyte.PackageTests/FSharp -c Release
```

To use local packages, pass the two properties of the [console example](../../../Acolyte.Examples/README.md).
On Linux, the build also publishes the C# program with trimming.

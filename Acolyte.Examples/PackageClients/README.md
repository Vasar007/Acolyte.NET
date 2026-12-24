# Package clients

These two console programs call Acolyte.NET as a user does. The build compiles and runs them with the new packages.

They use only the API of the version in [Directory.Build.props](../Directory.Build.props).
If a program compiles with that version but not with the new packages, the change breaks source code of users.
`Compatibility` in the C# client holds calls that a new overload or interface can break.
Each program prints the failed checks and returns their number.

```powershell
dotnet run --project Acolyte.Examples/PackageClients/CSharp -c Release
dotnet run --project Acolyte.Examples/PackageClients/FSharp -c Release
```

To use local packages, pass the two properties of the [console example](../README.md).
On Linux, the build also publishes the C# client with trimming.

# Run the console example

The example filters strings, finds the distance between two values and collects errors from several tasks.
It uses the published package in the [example build properties](Directory.Build.props).
Changes to the [library source](../Acolyte.NET/Libraries) do not affect this run.

Use a terminal with a .NET SDK and the .NET 5 runtime. The example targets .NET 5, which is out of support.
For a new project, use the [short C# example](../README.md#try-the-package).

From the repository root, run the following command in an interactive console.

```shell
dotnet run --project Acolyte.Examples/Applications/Acolyte.Examples.ConsoleApp -c Release
```

Look for `Distance between min and max: 14.` The three task errors are intentional.
[Program.cs](Applications/Acolyte.Examples.ConsoleApp/Program.cs) starts the failing tasks.
[Samples.cs](Applications/Acolyte.Examples.ConsoleApp/Samples.cs) collects their exceptions and prints them.
Press a key to exit. The final key read requires an interactive console.

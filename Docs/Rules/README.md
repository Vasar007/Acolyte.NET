# Acolyte analyzer rules

Select an ID for an example, a correction and the configuration for that rule.
The tables show the standalone package defaults. A project can enable more
rules with [Acolyte.Conventions](../../Sources/Conventions/README.md).

[C# rules](#c-rules) · [F# rules](#f-rules)

## C# rules

Install [Acolyte.CSharp.Analyzers](../../Sources/Analyzers/Acolyte.CSharp.Analyzers/README.md).
Info diagnostics appear as suggestions. To see a rule in build output,
set its severity to `warning` in the project's `.editorconfig`.
The testing rules recognize xUnit, NUnit and MSTest attributes.

| ID | Language | Category | Severity | Enabled by default | Code fix | Purpose |
| --- | --- | --- | --- | --- | --- | --- |
| [ACO1001](CSharp/ACO1001.md) | C# | Style | Info | Yes | Yes | End a multiline list with a comma. |
| [ACO1002](CSharp/ACO1002.md) | C# | Design | Info | Yes | No | Review internal access for test assemblies. |
| [ACO1003](CSharp/ACO1003.md) | C# | Style | Info | No | No | Align arguments and the closing parenthesis. |
| [ACO1004](CSharp/ACO1004.md) | C# | Style | Info | No | No | Review blocks of more than three comment lines. |
| [ACO2001](CSharp/ACO2001.md) | C# | Design | Info | No | No | Combine hash inputs with System.HashCode. |
| [ACO2002](CSharp/ACO2002.md) | C# | Design | Info | No | No | Review classes that callers need not extend. |
| [ACO2003](CSharp/ACO2003.md) | C# | Design | Info | No | No | Move named types to namespace scope. |
| [ACO2004](CSharp/ACO2004.md) | C# | Design | Info | No | No | Keep default values in the implementation. |
| [ACO2005](CSharp/ACO2005.md) | C# | Design | Info | No | No | Give public links a URI type. |
| [ACO2006](CSharp/ACO2006.md) | C# | Design | Info | No | No | Read UTC time through a time provider. |
| [ACO2007](CSharp/ACO2007.md) | C# | Design | Info | No | No | Replace public tuple results with named types. |
| [ACO2008](CSharp/ACO2008.md) | C# | Design | Info | No | No | Guard interactive console reads. |
| [ACO2009](CSharp/ACO2009.md) | C# | Design | Info | No | No | Review sensitive strings in record output. |
| [ACO2010](CSharp/ACO2010.md) | C# | Design | Info | No | No | Review required values in input models. |
| [ACO3001](CSharp/ACO3001.md) | C# | Testing | Info | No | No | Make fixture construction explicit. |
| [ACO3002](CSharp/ACO3002.md) | C# | Testing | Info | No | No | Replace sut with a name that describes the object. |
| [ACO3003](CSharp/ACO3003.md) | C# | Testing | Info | No | No | Replace tuple parameters in tests. |
| [ACO3004](CSharp/ACO3004.md) | C# | Testing | Info | No | No | Name a separate NUnit source type. |
| [ACO3005](CSharp/ACO3005.md) | C# | Testing | Info | No | No | Use Arrange, Act and Assert sections. |
| [ACO3006](CSharp/ACO3006.md) | C# | Testing | Info | No | No | Name the operation, condition and expected result. |
| [ACO3007](CSharp/ACO3007.md) | C# | Testing | Info | No | No | Declare the NUnit fixture and its parallel policy. |
| [ACO3008](CSharp/ACO3008.md) | C# | Testing | Info | No | No | Create interface substitutes in a builder. |
| [ACO3009](CSharp/ACO3009.md) | C# | Testing | Info | No | No | Review redundant async wrappers. |
| [ACO3010](CSharp/ACO3010.md) | C# | Testing | Info | No | No | Pass constructor arguments through unchanged. |
| [ACO3011](CSharp/ACO3011.md) | C# | Testing | Info | No | No | Keep private test helpers together at the end. |
| [ACO3012](CSharp/ACO3012.md) | C# | Testing | Info | No | No | Use one helper per dependency. |

## F# rules

Install [Acolyte.FSharp.Analyzers](../../Sources/Analyzers/Acolyte.FSharp.Analyzers/README.md).
The F# compiler service checks the project during the build.
Each F# article includes an example and a project setting.

| ID | Language | Category | Severity | Enabled by default | Code fix | Purpose |
| --- | --- | --- | --- | --- | --- | --- |
| [ACO1002](FSharp/ACO1002.md) | F# | Design | Warning | Yes | No | Review access to internals. |
| [ACO1004](FSharp/ACO1004.md) | F# | Style | Warning | Yes | No | Review long comment blocks. |
| [ACO2005](FSharp/ACO2005.md) | F# | Design | Warning | Yes | No | Give public links a URI type. |
| [ACO2006](FSharp/ACO2006.md) | F# | Design | Warning | Yes | No | Read UTC time through a time provider. |
| [ACO3002](FSharp/ACO3002.md) | F# | Testing | Warning | Yes | No | Use a descriptive test variable. |

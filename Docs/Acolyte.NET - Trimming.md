# Trimmed and Native AOT applications

Some helpers of Acolyte.CSharp find members by reflection or generate code at run time.
A trimmed application can lose these members. Acolyte.NET has no trim annotations yet, so your build can stay without a warning.

| Helper | Trimmed application | Native AOT application |
| --- | --- | --- |
| `EnumeratePublicInstanceProperties`, `EnumeratePublicInstanceFields` | Some members are missing | Some members are missing |
| `RequireStaticProperty`, `RequireStaticMethod` | `ArgumentException` for a removed member | `ArgumentException` for a removed member |
| `XmlHelper` | Works for the tested record | Fails if the members of the type are missing |
| `CastTo.FromChecked`, `ObjectCaster.CastChecked` | A type with its own checked operator loses data without an exception | `InvalidOperationException` for `Int128`, `Half` and other types with operators |

`CastTo` and `ObjectCaster` handle the numbers of .NET, for example `int`, `Int128` and `Half`, correctly in a trimmed application.
For your own type in a trimmed application, keep the operator.

```csharp
using System.Diagnostics.CodeAnalysis;

[DynamicDependency("op_CheckedExplicit", typeof(Quantity))]
static byte ToByte(Quantity quantity) => CastTo<byte>.FromChecked(quantity);
```

For objects that you read by reflection, keep the members of the type.
[Microsoft describes the options][trim] for a trimmed application.

[trim]: https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/fixing-warnings

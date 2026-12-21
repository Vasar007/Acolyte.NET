# Random durations

`NextTimeSpan` requires Acolyte.CSharp 4.2 or later.

Use `NextTimeSpan` in `Acolyte.Basic.Randomness` to choose a delay in ticks.
The lower bound is inclusive. The upper bound is exclusive unless both bounds are equal.
Equal bounds return that duration. Reversed bounds throw `ArgumentOutOfRangeException`.

The numeric helpers `StaticRandom.NextInt64(minValue, maxValue)` and
`NextDecimal(minValue, maxValue)` throw `ArgumentOutOfRangeException` for equal bounds.

```csharp
using System;
using Acolyte.Basic.Randomness;

var random = new Random(42);
var delay = random.NextTimeSpan(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5));
```

The single argument sets the maximum and starts the range at zero.
Use `StaticRandom.NextTimeSpan` for a shared generator.
For integer ranges, use [Random.NextInt64](https://learn.microsoft.com/en-us/dotnet/api/system.random.nextint64?view=net-10.0).
This .NET method accepts equal bounds and returns their common value.

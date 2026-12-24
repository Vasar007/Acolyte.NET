# Data sizes

`DataSize` requires Acolyte.CSharp 4.2 or later.

Use `DataSize` in `Acolyte.Numeric` to store a nonnegative `long` byte count.
Decimal units use powers of 1000. Binary units use powers of 1024.
Choose the unit on each conversion.

```csharp
using System;
using Acolyte.Numeric;

var size = DataSize.From(1.5m, DataSizeUnit.Kibibyte);
Console.WriteLine(size.Bytes); // 1536
decimal kilobytes = size.ToUnit(DataSizeUnit.Kilobyte); // 1.536
```

`From` rounds once to the nearest byte. At a tie it chooses the even count.
Negative input and unknown units throw `ArgumentOutOfRangeException`.
A rounded count above `long.MaxValue` throws `OverflowException`.
`ToUnit` uses decimal precision. Keep `Bytes` for exact storage.

## Compare sizes

Since 4.3, sizes have an order. Use `used > limit`, sort a list of sizes or pass them to the range guards.
The order uses the number of bytes, so `1 KiB` is larger than `1 kB`.

## Read JSON from another service

`DataSize` writes one property, `Bytes`. Use the same JSON options on both sides.
A web service often writes `{"bytes":1536}`. The default options of .NET do not find this name, and the size is zero.

```csharp
using System.Text.Json;

var web = new JsonSerializerOptions(JsonSerializerDefaults.Web);
var size = JsonSerializer.Deserialize<DataSize>("""{"bytes":1536}""", web);
```

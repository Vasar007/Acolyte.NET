# Parent directory names

`GetParentDirectoryName` requires Acolyte.CSharp 4.2 or later.

Use `PathHelper` in `Acolyte.IO` to read the name of the directory that contains a file or directory.
The helper ignores trailing separators. It never opens the path.

```csharp
using System;
using Acolyte.IO;

string? parent = PathHelper.GetParentDirectoryName("data/logs/archive/"); // logs
```

A root, a direct child of a root or a name without a parent returns `null`.
Dot segments stay literal. Windows recognizes both slash styles. On Linux a backslash belongs to the name.

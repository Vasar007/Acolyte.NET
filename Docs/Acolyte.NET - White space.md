# White space

These methods require Acolyte.CSharp 4.2 or later.

Use `Acolyte.Common` to turn a multiline label into one line or remove spaces from a code.
Both operations follow `char.IsWhiteSpace`, so they also recognize tabs and nonbreaking spaces.

```csharp
using System;
using Acolyte.Common;

string label = "  build\t42\r\nready ".CollapseWhiteSpace(); // build 42 ready
string code = " AB 12 ".RemoveWhiteSpace(); // AB12
```

`CollapseWhiteSpace` trims both ends and puts one space between words.
`RemoveWhiteSpace` joins the words. Both reject null and preserve all other characters.

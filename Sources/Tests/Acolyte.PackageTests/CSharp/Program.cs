using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Acolyte.Assertions;
using Acolyte.Basic.Disposal;
using Acolyte.Basic.Randomness;
using Acolyte.Collections;
using Acolyte.Collections.Concurrent;
using Acolyte.Common;
using Acolyte.Common.Monads;
using Acolyte.Enumerations;
using Acolyte.Linq;
using Acolyte.Numeric;
using Acolyte.PackageTests;
using Acolyte.Threading.Tasks;
using Microsoft.FSharp.Collections;

int failures = 0;

string[] words = ["pear", "Apple", "fig"];
Check("join", words.ToSingleString() == "'pear', 'Apple', 'fig'");
Check("search", words.IndexOf("apple", StringComparer.OrdinalIgnoreCase) == 1);
Check("limits", new[] { 5, -7, 12 }.MinMax() == (-7, 12));

var outcomes = await TaskHelper.WhenAllResultsOrExceptions(
    Task.FromResult(1), Task.FromException<int>(new FormatException())
);
var (results, errors) = outcomes.UnwrapResultsOrExceptions();
Check("outcomes", results.SequenceEqual([1]) && errors.Single() is FormatException);
var never = new TaskCompletionSource<int>();
Check("timeout", await never.Task.AwaitWithTimeoutAndFallbackAsync(TimeSpan.FromMilliseconds(5), () => 9) == 9);
int[] doubled = await new[] { 1, 2 }.ParallelForEachAwaitAsync(item => Task.FromResult(item * 2));
Check("loop", doubled.SequenceEqual([2, 4]));

var set = new ConcurrentHashSet<int> { 1, 2 };
set.UnionWith(new ConcurrentHashSet<int> { 3 });
Check("set", set.SetEquals([3, 2, 1]));
var cache = new ConcurrentDictionary<string, string>();
Check("new entry", cache.IsAddedNotGotten("a", key => key + "!", out string? value) && value == "a!");
Check("old entry", !cache.IsAddedNotGotten("a", _ => "x", out _));
var pairs = new TwoWayDictionary<string, int> { { "one", 1 } };
Check("pair", pairs["one"] == 1 && pairs[1] == "one");

int disposals = 0;
await using (var scope = new DisposableScope())
{
    scope.Capture(new DisposableAction(() => ++disposals));
}

Check("scope", disposals == 1);
Check("description", Level.High.GetDescription() == "Top");
Check("enum values", EnumHelper.GetValues<Level>().SequenceEqual([Level.Low, Level.High]));
Check("enum guard", Level.High.ThrowIfUndefined() == Level.High);
Check("size", DataSize.From(1.5m, DataSizeUnit.Kibibyte).Bytes == 1536);
Check("random", new Random(1).NextDouble(1, 2) is >= 1 and < 2);
Check("monad", "text".With(text => text.Length) == 4);

FSharpList<int> list = Acolyte.Functional.Collections.ListEx.appendSingleton(3, ListModule.OfSeq([1, 2]));
Check("F# list", list.SequenceEqual([1, 2, 3]));

Check("method group", Compatibility.ReadElement(new XElement("item", "15")) == 15);
Check("attribute", Compatibility.ReadAttribute(new XElement("item", new XAttribute("id", 7)), "id") == 7);
Check("sort key", Compatibility.GetSortKey(new DataSize(5)) is 5L);
var reader = new Lazy<StringReader?>(new StringReader(string.Empty));
_ = reader.Value;
Compatibility.DisposeExplicitly(reader);
Compatibility.DisposeReader(reader);
await Compatibility.DisposeAsync(new MemoryStream());

var probe = new ProviderProbe();
Check("lazy format provider", new FormatString("{0}", probe).Value == "null");
Check("extended format provider", new ExpendableFormatString("{0}", probe).Format() == "null");

Console.WriteLine(failures == 0 ? "The C# client passed." : $"{failures} checks of the C# client failed.");
return failures;

void Check(string name, bool isPassed)
{
    if (isPassed) return;

    ++failures;
    Console.WriteLine($"FAILED {name}");
}

internal enum Level
{
    Low,

    [Description("Top")]
    High
}

internal sealed class ProviderProbe : IFormattable
{
    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        return formatProvider is null ? "null" : "explicit";
    }
}

# Collections and Aggregates

When several cards carry the same label, the number of labels on cards and the number of filter
options can differ. Choose the result type according to what the consumer needs to display.

| Method | What the consumer sees |
| --- | --- |
| `ToViewableList` | All active occurrences in arrival order, including duplicates |
| `ToViewableSet` | One entry per distinct value until the last equal occurrence leaves |
| `ToViewableProperty` | The latest arrival, retained even after it leaves |
| `LastOrDefault` | The most recent arrival still present, or the type's default value |

## Keep distinct filter options

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

using var scope = Lifetime.Define();
var labels = new ViewableList<string> { "bug", "bug", "docs" };
var source = labels.AsViewable();
var options = source.ToViewableSet(scope.Lifetime);
var latest = source.ToViewableProperty(scope.Lifetime);
var lastActive = source.LastOrDefault(scope.Lifetime);

labels.RemoveAt(0);
Console.WriteLine(options.Count);    // 2
labels.Remove("docs");
Console.WriteLine(latest.Value);     // docs
Console.WriteLine(lastActive.Value); // bug
```

If the source starts empty, check `latest.Maybe.HasValue` before reading `latest.Value`.
For labels that differ only in case, pass `StringComparer.OrdinalIgnoreCase` as the second
argument to `ToViewableSet`.

## Track estimates

Aggregates such as `Count` and `Sum` return read-only properties. Use `Value` for the current
number or `Advise` to receive updates over a lifetime.

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

using var scope = Lifetime.Define();
var hours = new ViewableList<float> { 2, 4 };
var total = hours.Sum(scope.Lifetime);
var mean = hours.Average(scope.Lifetime);

total.Advise(scope.Lifetime, value => Console.WriteLine($"Hours = {value}"));
hours.Add(6);
Console.WriteLine($"Mean = {mean.Value}");
```

```text
Hours = 6
Hours = 12
Mean = 4
```

The subscription receives the initial total immediately. For an empty list, the sum is zero
and the average is `null`. See [CountExtensions](../api/Linq.Reactive.CountExtensions.yml) for
the supported input types and [ViewableExtensions](../api/Linq.Reactive.ViewableExtensions.yml)
for the collection conversions.

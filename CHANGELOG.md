# Changelog

## 1.0.0 - 2026-12-26

Initial release of ReactiveLINQ for .NET 9, .NET Framework 4.7.2, and .NET Standard 2.0.

### Added

- Observe current and future elements through `IViewableSource<T>`. Each occurrence has a lifetime that ends when it leaves the view or the observation stops.
- Compose queries with `Select`, `Where`, and `SelectMany` using C# query syntax or extension methods. Reactive predicates update membership as their values change.
- Join elements by fixed or changing keys with `Join`. Group elements by key with `GroupBy` and access the current groups through `ToLookup`.
- Pair elements in arrival order with `Zip` or form all active pairs with `Cross`.
- Track query results as read-only lists, sets, and properties. Observe counts, sums, averages, and other aggregates as inputs change.
- Use XML documentation in IntelliSense and follow the examples in the package README.

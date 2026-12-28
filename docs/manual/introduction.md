# Introduction

A team dashboard shows a row for every open card on a visible board. If someone closes a card, one
row disappears. Hiding a board removes all its rows at once. When the board returns, its rows should
include any cards that appeared while it was hidden.

ReactiveLINQ lets you express those rules in a query. The query describes which rows belong in the
view. A consumer can keep a read-only list of rows or handle each arrival and register its cleanup.
Both approaches use lifetimes from `JetBrains.Lifetimes`.

## Build a view

1. [Getting Started](getting-started.md) installs the package and follows a card through a query.
2. [Core Concepts](core-concepts.md) distinguishes the lifetime of a row from that of the whole dashboard.
3. [Filtering and Projection](filtering-and-projection.md) shows when a property change updates a result.

## Choose an operator

| What should the dashboard do? | Guide |
| --- | --- |
| Display each card with its owner's name | [Combining Sources](combining-sources.md) |
| Keep a section for each active team | [Groups and Lookups](groups-and-lookups.md) |
| Show a running total or a list of unique labels | [Collections and Aggregates](collections-and-aggregates.md) |
| Stop watching a hidden board and resume when it returns | [Common Patterns](common-patterns.md) |

The examples use standalone C# programs with .NET 9 implicit usings. For overloads and parameter
descriptions, see the [API reference](../api/Linq.Reactive.yml).

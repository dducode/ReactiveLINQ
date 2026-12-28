# Common Patterns

## Build a dashboard with a live count

The dashboard needs one row per card on a visible board. Hiding a board should stop its cards
from contributing to both the list and the count. Showing it again should pick up any edits
made while it was hidden.

```csharp
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive;

using var window = Lifetime.Define();
var inbox = new Board("Inbox", new(true), new() { "Fix login" });
var backlog = new Board("Backlog", new(true), new() { "Write tests" });
var boards = new ViewableList<Board> { inbox, backlog };

var dashboard =
    from board in boards.AsViewable()
    where board.Visible.AsSource()
    from card in board.Cards.AsViewable()
    select $"{board.Name} / {card}";

var rows = dashboard.ToViewableList(window.Lifetime);
var count = rows.Count(window.Lifetime);
void Print() => Console.WriteLine($"Rows = {count.Value} | {string.Join(", ", rows)}");

Print();
inbox.Visible.Value = false;
inbox.Cards.Add("Review logs");
Print();
inbox.Visible.Value = true;
Print();

record Board(string Name, ViewableProperty<bool> Visible, ViewableList<string> Cards);
```

```text
Rows = 2 | Inbox / Fix login, Backlog / Write tests
Rows = 1 | Backlog / Write tests
Rows = 3 | Backlog / Write tests, Inbox / Fix login, Inbox / Review logs
```

## Share the computed rows

The call to `ToViewableList` starts the dashboard query. The count observes that list, so the
board filter and card projection run once per observation of the dashboard. If a consumer only
needs the number, call `dashboard.Count(window.Lifetime)` directly and skip the list.

## Tie nested observations to membership

The second `from` uses [SelectMany](../api/Linq.Reactive.SelectManyExtensions.yml). Its observation
of a board's cards lasts only while the board passes [Where](filtering-and-projection.md).
Hiding *Inbox* ends that observation. Adding *Review logs* now changes only the underlying board.

When *Inbox* returns, a new observation reads both current cards. Their rows appear after *Backlog*
because the result list records arrival order. Closing the window ends all remaining observations
through their shared [lifetime](core-concepts.md).

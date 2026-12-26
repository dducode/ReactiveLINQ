using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive.Tests;

public class GroupByTests {

  [Fact]
  public void GroupEntries() {
    using LifetimeDefinition def = Lifetime.Define();
    var entries = new ViewableList<GroupEntry<int, string>> { new(0, "A"), new(1, "B"), new(2, "C") };
    IViewableSource<IViewableGrouping<int, string>> grouping = from entry in entries.AsViewable() group entry.Value.Value by entry.Key.Value;
    IViewableLookup<int, string> lookup = grouping.ToLookup(def.Lifetime);

    Assert.Equal(["A"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));

    entries.Add(new GroupEntry<int, string>(0, "D"));
    Assert.Equal(["A", "D"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));

    entries.RemoveAt(0);
    Assert.Equal(["D"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));
  }

  [Fact]
  public void GroupEntriesByKey() {
    using LifetimeDefinition def = Lifetime.Define();
    var entries = new ViewableList<GroupEntry<int, string>> { new(0, "A"), new(1, "B"), new(2, "C") };
    IViewableSource<IViewableGrouping<int, string>> grouping = from entry in entries.AsViewable() group entry.Value.Value by entry.Key.AsSource();
    IViewableLookup<int, string> lookup = grouping.ToLookup(def.Lifetime);

    Assert.Equal(["A"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));

    entries[0].Key.Value = 1;
    Assert.Equal([], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B", "A"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));

    entries.Add(new GroupEntry<int, string>(2, "D"));
    Assert.Equal([], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B", "A"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C", "D"], lookup[2].ToViewableList(def.Lifetime));

    entries.RemoveAt(0);
    Assert.Equal([], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C", "D"], lookup[2].ToViewableList(def.Lifetime));
  }

  [Fact]
  public void GroupEntriesByValue() {
    using LifetimeDefinition def = Lifetime.Define();
    var entries = new ViewableList<GroupEntry<int, string>> { new(0, "A"), new(1, "B"), new(2, "C") };
    IViewableSource<IViewableGrouping<int, string>> grouping = from entry in entries.AsViewable() group entry.Value.AsSource() by entry.Key.Value;
    IViewableLookup<int, string> lookup = grouping.ToLookup(def.Lifetime);

    Assert.Equal(["A"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));

    entries[0].Value.Value = "D";
    Assert.Equal(["D"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));

    entries.Add(new GroupEntry<int, string>(0, "E"));
    Assert.Equal(["D", "E"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));

    entries.RemoveAt(2);
    Assert.Equal(["D", "E"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal([], lookup[2].ToViewableList(def.Lifetime));
  }

  [Fact]
  public void GroupEntriesByBothKeyAndValue() {
    using LifetimeDefinition def = Lifetime.Define();
    var entries = new ViewableList<GroupEntry<int, string>> { new(0, "A"), new(1, "B"), new(2, "C") };
    IViewableSource<IViewableGrouping<int, string>> grouping = from entry in entries.AsViewable() group entry.Value.AsSource() by entry.Key.AsSource();
    IViewableLookup<int, string> lookup = grouping.ToLookup(def.Lifetime);

    Assert.Equal(["A"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));

    entries[0].Value.Value = "D";

    Assert.Equal(["D"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal(["B"], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));

    entries[1].Key.Value = 0;
    Assert.Equal(["D", "B"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal([], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));

    entries.Add(new GroupEntry<int, string>(1, ""));
    Assert.Equal(["D", "B"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal([""], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));

    entries.RemoveAt(0);
    Assert.Equal(["B"], lookup[0].ToViewableList(def.Lifetime));
    Assert.Equal([""], lookup[1].ToViewableList(def.Lifetime));
    Assert.Equal(["C"], lookup[2].ToViewableList(def.Lifetime));
  }

}
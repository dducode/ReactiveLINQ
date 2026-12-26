using JetBrains.Annotations;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive.Tests;

[TestSubject(typeof(JoinSource<,,,>))]
public class JoinSourceTests {

  [Fact]
  public void JoinEntriesTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var outerEntries = new ViewableList<GroupEntry<int, string>> { new(1, "A"), new(2, "B") };
    var innerEntries = new ViewableList<GroupEntry<int, string>> { new(1, "C"), new(2, "D") };

    IViewableSource<string> source = from outer in outerEntries.AsViewable()
      join inner in innerEntries.AsViewable() on outer.Key.Value equals inner.Key.Value
      select $"{outer.Value.Value}{inner.Value.Value}";

    IReadonlyViewableList<string> list = source.ToViewableList(def.Lifetime);
    Assert.Equal(["AC", "BD"], list);

    outerEntries.Add(new GroupEntry<int, string>(3, "E"));
    Assert.Equal(["AC", "BD"], list);

    innerEntries.Add(new GroupEntry<int, string>(3, "F"));
    Assert.Equal(["AC", "BD", "EF"], list);

    outerEntries.RemoveAt(0);
    Assert.Equal(["BD", "EF"], list);
  }

  [Fact]
  public void JoinEntriesByOuterKeyTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var outerEntries = new ViewableList<GroupEntry<int, string>> { new(1, "A"), new(2, "B") };
    var innerEntries = new ViewableList<GroupEntry<int, string>> { new(1, "C"), new(2, "D") };

    IViewableSource<string> source = from outer in outerEntries.AsViewable()
      join inner in innerEntries.AsViewable() on outer.Key.AsSource() equals inner.Key.Value
      select $"{outer.Value.Value}{inner.Value.Value}";

    IReadonlyViewableList<string> list = source.ToViewableList(def.Lifetime);
    Assert.Equal(["AC", "BD"], list);

    outerEntries[0].Key.Value = 2;
    Assert.Equal(["BD", "AD"], list);
  }

  [Fact]
  public void JoinEntriesByInnerKeyTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var outerEntries = new ViewableList<GroupEntry<int, string>> { new(1, "A"), new(2, "B") };
    var innerEntries = new ViewableList<GroupEntry<int, string>> { new(1, "C"), new(2, "D") };

    IViewableSource<string> source = from outer in outerEntries.AsViewable()
      join inner in innerEntries.AsViewable() on outer.Key.Value equals inner.Key.AsSource()
      select $"{outer.Value.Value}{inner.Value.Value}";

    IReadonlyViewableList<string> list = source.ToViewableList(def.Lifetime);
    Assert.Equal(["AC", "BD"], list);

    innerEntries[0].Key.Value = 2;
    Assert.Equal(["BD", "BC"], list);
  }

  [Fact]
  public void JoinEntriesByBothInnerAndOuterKeysTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var outerEntries = new ViewableList<GroupEntry<int, string>> { new(1, "A"), new(2, "B") };
    var innerEntries = new ViewableList<GroupEntry<int, string>> { new(1, "C"), new(2, "D") };

    IViewableSource<string> source = from outer in outerEntries.AsViewable()
      join inner in innerEntries.AsViewable() on outer.Key.AsSource() equals inner.Key.AsSource()
      select $"{outer.Value.Value}{inner.Value.Value}";

    IReadonlyViewableList<string> list = source.ToViewableList(def.Lifetime);
    Assert.Equal(["AC", "BD"], list);

    innerEntries[0].Key.Value = 2;
    Assert.Equal(["BD", "BC"], list);

    outerEntries[0].Key.Value = 2;
    Assert.Equal(["BD", "BC", "AC", "AD"], list);
  }

}
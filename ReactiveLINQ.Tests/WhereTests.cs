using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive.Tests;

public class WhereTests {

  [Fact]
  public void WhereSourceTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var source = new ViewableProperty<int>();
    IReadonlyProperty<int> property = (from x in source where x > 0 select x).ToViewableProperty(def.Lifetime);

    source.Value = 42;
    Assert.Equal(42, property.Value);

    source.Value = -1;
    Assert.Equal(42, property.Value);
  }

  [Fact]
  public void WhereListTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var source = new ViewableList<int> { 2, 3, 6, 1, 10, 4, 9, 5 };
    IReadonlyViewableList<int> list = (from x in source where x >= 5 select x).ToViewableList(def.Lifetime);
    Assert.Equal([6, 10, 9, 5], list);

    source[0] = 12;
    Assert.Equal([6, 10, 9, 5, 12], list);

    source[2] = 4;
    Assert.Equal([10, 9, 5, 12], list);

    source[3] = 2;
    Assert.Equal([10, 9, 5, 12], list);

    source[6] = 17;
    Assert.Equal([10, 5, 12, 17], list);

    source.Insert(2, 11);
    Assert.Equal([10, 5, 12, 17, 11], list);

    source.Insert(2, 1);
    Assert.Equal([10, 5, 12, 17, 11], list);

    source.RemoveAt(3);
    Assert.Equal([10, 5, 12, 17], list);

    source.RemoveAt(2);
    Assert.Equal([10, 5, 12, 17], list);
  }

  [Fact]
  public void OnlyPositiveNumbersTest() {
    using LifetimeDefinition def = Lifetime.Define();
    Entry<int> first = new(10);
    Entry<int> second = new(20);
    Entry<int> third = new(30);
    var numberEntries = new ViewableList<Entry<int>> { first, second, third };

    IViewableSource<Entry<int>> source = from entry in numberEntries
      where from value in entry.Value.AsSource() select value > 0
      select entry;

    IReadonlyViewableList<Entry<int>> filtered = source.ToViewableList(def.Lifetime);
    Assert.Equal([first, second, third], filtered);

    second.Value.Value = -10;
    Assert.Equal([first, third], filtered);

    numberEntries.Remove(second);
    Assert.Equal([first, third], filtered);

    second.Value.Value = 100;
    Assert.Equal([first, third], filtered);

    numberEntries.Add(second);
    Assert.Equal([first, third, second], filtered);

    third.Value.Value = 50;
    Assert.Equal([first, third, second], filtered);
  }

}
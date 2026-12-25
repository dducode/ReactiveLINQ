using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive.Tests;

public class SelectManyTests {

  [Fact]
  public void SelectManyNums() {
    using LifetimeDefinition def = Lifetime.Define();
    var groups = new ViewableList<Group<int>> {
      new() { Items = { 1, 2, 3 } },
      new() { Items = { 3, 4 } },
      new() { Items = { 5, 6 } }
    };

    IViewableSource<int> source = from g in groups
      from item in g.Items
      select item;

    IReadonlyViewableList<int> allNums = source.ToViewableList(def.Lifetime);
    Assert.Equal([1, 2, 3, 3, 4, 5, 6], allNums);

    groups[0].Items.Remove(3);
    Assert.Equal([1, 2, 3, 4, 5, 6], allNums);

    Group<int> group = groups[1];
    groups.RemoveAt(1);
    Assert.Equal([1, 2, 5, 6], allNums);

    group.Items.Add(42);
    Assert.Equal([1, 2, 5, 6], allNums);

    groups.Add(new Group<int>());
    Assert.Equal([1, 2, 5, 6], allNums);

    groups[^1].Items.Add(0);
    Assert.Equal([1, 2, 5, 6, 0], allNums);
  }

  [Fact]
  public void SelectValuesFromProperties() {
    using LifetimeDefinition def = Lifetime.Define();
    var entries = new ViewableList<Entry<int>> {
      new(1), new(2), new(3)
    };

    IViewableSource<int> source = from entry in entries
      from num in entry.Value
      select num;

    IReadonlyViewableList<int> allNums = source.ToViewableList(def.Lifetime);
    Assert.Equal([1, 2, 3], allNums);

    entries[1].Value.Value = 4;
    Assert.Equal([1, 3, 4], allNums);

    Entry<int> last = entries[^1];
    entries.Remove(last);
    Assert.Equal([1, 4], allNums);

    last.Value.Value = 6;
    Assert.Equal([1, 4], allNums);

    entries.Add(last);
    Assert.Equal([1, 4, 6], allNums);
  }

  [Fact]
  public void SelectValuesFromSelectedGroup() {
    using LifetimeDefinition def = Lifetime.Define();
    var first = new Group<int> { Items = { 1, 2, 3 } };
    var second = new Group<int> { Items = { 3, 4, 5 } };
    var property = new ViewableProperty<Group<int>>(first);

    IViewableSource<int> source = from g in property
      from item in g.Items
      select item;

    IReadonlyViewableList<int> allNums = source.ToViewableList(def.Lifetime);
    Assert.Equal([1, 2, 3], allNums);

    first.Items[1] = 4;
    Assert.Equal([1, 3, 4], allNums);

    property.Value = second;
    Assert.Equal([3, 4, 5], allNums);

    first.Items[1] = 2;
    Assert.Equal([3, 4, 5], allNums);

    property.Value = first;
    Assert.Equal([1, 2, 3], allNums);
  }

  [Fact]
  public void SelectValueFromSelectedEntry() {
    using LifetimeDefinition def = Lifetime.Define();
    var first = new Entry<int>(1);
    var second = new Entry<int>(2);
    var property = new ViewableProperty<Entry<int>>(first);

    IViewableSource<int> source = from entry in property
      from num in entry.Value
      select num;

    IReadonlyProperty<int> selectedNum = source.ToViewableProperty(def.Lifetime);
    Assert.Equal(1, selectedNum.Value);

    first.Value.Value = 4;
    Assert.Equal(4, selectedNum.Value);

    property.Value = second;
    Assert.Equal(2, selectedNum.Value);

    first.Value.Value = 5;
    Assert.Equal(2, selectedNum.Value);

    property.Value = first;
    Assert.Equal(5, selectedNum.Value);
  }

}
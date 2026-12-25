using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive.Tests;

public class SelectTests {

  [Fact]
  public void SelectSourceTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var source = new ViewableProperty<int>();
    IReadonlyProperty<int> property = (from x in source select x * x).ToViewableProperty(def.Lifetime);

    source.Value = 6;
    Assert.Equal(36, property.Value);

    source.Value = 2;
    Assert.Equal(4, property.Value);
  }

  [Fact]
  public void SelectListTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var source = new ViewableList<int> { 1, 2, 3, 4, 5 };
    IReadonlyViewableList<int> list = (from x in source select x * x).ToViewableList(def.Lifetime);
    Assert.Equal([1, 4, 9, 16, 25], list);

    source.RemoveAt(0);
    Assert.Equal([4, 9, 16, 25], list);

    source.Insert(2, 12);
    Assert.Equal([4, 9, 16, 25, 144], list);

    source[0] = 9;
    Assert.Equal([9, 16, 25, 144, 81], list);
  }

  [Fact]
  public void SelectSetTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var source = new ViewableSet<int> { 1, 2, 3, 4, 5 };
    IReadonlyViewableSet<int> set = (from x in source select x * x).ToViewableSet(def.Lifetime);

    Assert.Contains(9, set);
    source.Remove(3);
    Assert.DoesNotContain(9, set);

    Assert.DoesNotContain(121, set);
    source.Add(11);
    Assert.Contains(121, set);
  }

}
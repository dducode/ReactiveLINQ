using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive.Tests;

public class CountTests {

  [Fact]
  public void CountLiterals() {
    using LifetimeDefinition def = Lifetime.Define();
    var literals = new ViewableList<char> { 'A', 'B', 'C' };
    IReadonlyProperty<int> literalsCount = literals.Count(def.Lifetime);
    Assert.Equal(3, literalsCount.Value);

    literals.Add('D');
    Assert.Equal(4, literalsCount.Value);

    literals.Clear();
    Assert.Equal(0, literalsCount.Value);
  }

  [Fact]
  public void CountPositiveNums() {
    using LifetimeDefinition def = Lifetime.Define();
    var nums = new ViewableList<int> { -1, 0, 1 };
    IReadonlyProperty<int> positiveNumsCount = nums.Count(def.Lifetime, x => x > 0);
    Assert.Equal(1, positiveNumsCount.Value);

    nums.Add(1);
    Assert.Equal(2, positiveNumsCount.Value);

    nums.Remove(-1);
    Assert.Equal(2, positiveNumsCount.Value);
  }

  [Fact]
  public void CountNotEmptyProperties() {
    using LifetimeDefinition def = Lifetime.Define();
    var names = new ViewableList<Entry<string>> {
      new(), new(string.Empty), new("value")
    };

    IReadonlyProperty<int> nonEmptyNamesCount = names.Count(def.Lifetime, entry => entry.Value.AsSource().Select(value => !string.IsNullOrEmpty(value)));
    Assert.Equal(1, nonEmptyNamesCount.Value);

    names[0].Value.Value = "value";
    Assert.Equal(2, nonEmptyNamesCount.Value);

    Entry<string> entry = names[1];
    names.RemoveAt(1);
    Assert.Equal(2, nonEmptyNamesCount.Value);

    entry.Value.Value = "value";
    Assert.Equal(2, nonEmptyNamesCount.Value);

    names.Add(entry);
    Assert.Equal(3, nonEmptyNamesCount.Value);

    names[2].Value.Value = null;
    Assert.Equal(2, nonEmptyNamesCount.Value);

    names.RemoveAt(0);
    Assert.Equal(1, nonEmptyNamesCount.Value);
  }

}
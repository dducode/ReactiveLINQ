using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive.Tests;

public class AllTests {

  [Fact]
  public void AllNumsIsNotNegative() {
    using LifetimeDefinition def = Lifetime.Define();
    var nums = new ViewableList<int> { -1, 0, 1 };
    IReadonlyProperty<bool> all = nums.All(def.Lifetime, i => i >= 0);
    Assert.False(all.Value);
    nums[0] = 2;
    Assert.True(all.Value);
  }

  [Fact]
  public void AllNamesIsCorrect() {
    using LifetimeDefinition def = Lifetime.Define();
    var names = new ViewableList<Entry<string>> {
      new() { Value = { Value = "" } },
      new() { Value = { Value = null } },
      new() { Value = { Value = "name" } },
    };

    IReadonlyProperty<bool> allNamesIsCorrect = names.All(def.Lifetime, entry => entry.Value.AsSource().Select(name => !string.IsNullOrWhiteSpace(name)));
    Assert.False(allNamesIsCorrect.Value);
    names[0].Value.Value = "name";
    Assert.False(allNamesIsCorrect.Value);
    names[1].Value.Value = "name";
    Assert.True(allNamesIsCorrect.Value);
  }

}
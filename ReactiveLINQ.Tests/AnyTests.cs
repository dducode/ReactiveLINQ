using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive.Tests;

public class AnyTests {

  [Fact]
  public void AnyNumIsPositive() {
    using LifetimeDefinition def = Lifetime.Define();
    var nums = new ViewableList<int> { -3, -2, -1 };
    IReadonlyProperty<bool> anyIsPositive = nums.Any(def.Lifetime, i => i > 0);
    Assert.False(anyIsPositive.Value);

    nums.Add(1);
    Assert.True(anyIsPositive.Value);

    nums.Remove(-2);
    Assert.True(anyIsPositive.Value);
  }

  [Fact]
  public void AnyNameIsCorrect() {
    using LifetimeDefinition def = Lifetime.Define();
    var names = new ViewableList<Entry<string>> { new(), new("") };
    IReadonlyProperty<bool> anyIsCorrect = names.Any(def.Lifetime, entry => entry.Value.AsSource().Select(n => !string.IsNullOrWhiteSpace(n)));
    Assert.False(anyIsCorrect.Value);

    names[0].Value.Value = "name";
    Assert.True(anyIsCorrect.Value);

    names[1].Value.Value = null;
    Assert.True(anyIsCorrect.Value);
  }

}
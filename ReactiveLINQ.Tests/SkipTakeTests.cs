using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive.Tests;

public class SkipTakeTests {

  [Fact]
  public void SkipFirstTwoElements() {
    using LifetimeDefinition def = Lifetime.Define();
    var source = new Signal<char>();
    var result = new ViewableProperty<char>();

    source.Skip(2).Advise(def.Lifetime, c => result.Value = c);
    Assert.False(result.HasValue());

    source.Fire('A');
    Assert.False(result.HasValue());

    source.Fire('B');
    Assert.False(result.HasValue());

    source.Fire('C');
    Assert.True(result.HasValue());
    Assert.Equal('C', result.Value);
  }

  [Fact]
  public void TakeFirstTwoElements() {
    using LifetimeDefinition def = Lifetime.Define();
    var source = new Signal<char>();
    var result = new ViewableProperty<char>();

    source.Take(2).Advise(def.Lifetime, c => result.Value = c);
    Assert.False(result.HasValue());

    source.Fire('A');
    Assert.True(result.HasValue());
    Assert.Equal('A', result.Value);

    source.Fire('B');
    Assert.Equal('B', result.Value);

    source.Fire('C');
    Assert.NotEqual('C', result.Value);
  }

}
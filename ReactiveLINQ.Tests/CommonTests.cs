using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive.Tests;

public class CommonTests {

  [Fact]
  public void CleanupListAfterLifetimeTermination() {
    LifetimeDefinition def = Lifetime.Define();
    var list = new ViewableList<int> { 1, 2, 3 };
    IReadonlyViewableList<int> result = list.AsViewable().ToViewableList(def.Lifetime);
    Assert.Equal([1, 2, 3], result);

    def.Terminate();
    Assert.Equal([], result);

    list.Add(4);
    Assert.Equal([], result);
  }

}
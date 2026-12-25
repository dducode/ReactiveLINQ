using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive.Tests;

public class IntersectTests {

  [Fact]
  public void IntersectTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var firstLiterals = new ViewableList<string> { "A", "B", "C" };
    var secondLiterals = new ViewableList<string> { "B", "C", "D" };
    IReadonlyViewableList<string> intersect = firstLiterals.Intersect(secondLiterals).ToViewableList(def.Lifetime);
    Assert.Equal(["B", "C"], intersect);

    firstLiterals.Add("B");
    Assert.Equal(["B", "C"], intersect);

    secondLiterals.Remove("C");
    Assert.Equal(["B"], intersect);

    firstLiterals.Remove("A");
    Assert.Equal(["B"], intersect);

    firstLiterals.Add("D");
    Assert.Equal(["B", "D"], intersect);
  }

}
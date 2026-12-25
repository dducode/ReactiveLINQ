using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive.Tests;

public class CrossTests {

  [Fact]
  public void CombineNumsAndLiterals() {
    using LifetimeDefinition def = Lifetime.Define();
    var nums = new ViewableList<int> { 1, 2 };
    var literals = new ViewableList<char> { 'A', 'B' };
    IReadonlyViewableList<string> result = nums.AsViewable()
      .Cross(literals.AsViewable(), (_, i, c) => $"{i}{c}")
      .ToViewableList(def.Lifetime);

    Assert.Equal(["1A", "1B", "2A", "2B"], result);

    nums.Add(3);
    Assert.Equal(["1A", "1B", "2A", "2B", "3A", "3B"], result);
    
    literals.Remove('A');
    Assert.Equal(["1B", "2B", "3B"], result);
  }

}
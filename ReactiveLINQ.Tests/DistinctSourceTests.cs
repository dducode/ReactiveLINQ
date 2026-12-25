using JetBrains.Annotations;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive.Tests;

[TestSubject(typeof(DistinctSource<>))]
public class DistinctSourceTests {

  [Fact]
  public void UniqueNumsTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var nums = new ViewableList<int> { 1, 1, 2, 3, 3 };
    IReadonlyViewableList<int> uniqueNums = nums.AsViewable().Distinct().ToViewableList(def.Lifetime);
    Assert.Equal([1, 2, 3], uniqueNums);

    nums.Add(4);
    Assert.Equal([1, 2, 3, 4], uniqueNums);

    nums.Add(4);
    Assert.Equal([1, 2, 3, 4], uniqueNums);

    nums.Remove(1);
    Assert.Equal([1, 2, 3, 4], uniqueNums);

    nums.Remove(1);
    Assert.Equal([2, 3, 4], uniqueNums);
  }

}
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive.Tests;

public class GroupByTests {

  [Fact]
  public void GroupNumsByClass() {
    using LifetimeDefinition def = Lifetime.Define();
    var nums = new ViewableList<int> { -2, -1, 0, 1, 2 };

    IViewableSource<IViewableGrouping<NumSign, int>> source = from num in nums.AsViewable() group num by Sign(num);

    IViewableLookup<NumSign, int> groupedNums = source.ToLookup(def.Lifetime);
    Assert.Equal([-2, -1], groupedNums[NumSign.Negative].ToViewableList(def.Lifetime));
    Assert.Equal([0], groupedNums[NumSign.Zero].ToViewableList(def.Lifetime));
    Assert.Equal([1, 2], groupedNums[NumSign.Positive].ToViewableList(def.Lifetime));

    nums.Add(0);
    Assert.Equal([-2, -1], groupedNums[NumSign.Negative].ToViewableList(def.Lifetime));
    Assert.Equal([0, 0], groupedNums[NumSign.Zero].ToViewableList(def.Lifetime));
    Assert.Equal([1, 2], groupedNums[NumSign.Positive].ToViewableList(def.Lifetime));

    nums.Remove(-2);
    nums.Remove(-1);
    Assert.Equal([0, 0], groupedNums[NumSign.Zero].ToViewableList(def.Lifetime));
    Assert.Equal([1, 2], groupedNums[NumSign.Positive].ToViewableList(def.Lifetime));
    Assert.False(groupedNums.Contains(NumSign.Negative));

    return;

    NumSign Sign(int num) {
      return num switch {
        < 0 => NumSign.Negative,
        0 => NumSign.Zero,
        > 0 => NumSign.Positive
      };
    }
  }

  private enum NumSign {

    Negative,
    Zero,
    Positive

  }

}
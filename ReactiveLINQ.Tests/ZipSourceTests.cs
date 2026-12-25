using JetBrains.Annotations;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive.Tests;

[TestSubject(typeof(ZipSource<,,>))]
public class ZipSourceTests {

  [Fact]
  public void PairsElementsInArrivalOrderFromEitherSource() {
    using LifetimeDefinition def = Lifetime.Define();
    var numbers = new ViewableList<int> { 1, 2, 3 };
    var letters = new ViewableList<string> { "A" };
    IReadonlyViewableList<(int, string)> pairs = numbers.AsViewable().Zip(letters.AsViewable()).ToViewableList(def.Lifetime);

    Assert.Equal([(1, "A")], pairs);

    letters.Add("B");
    letters.Add("C");
    letters.Add("D");
    letters.Add("E");
    Assert.Equal([(1, "A"), (2, "B"), (3, "C")], pairs);

    numbers.Add(4);
    numbers.Add(5);
    Assert.Equal([(1, "A"), (2, "B"), (3, "C"), (4, "D"), (5, "E")], pairs);
  }

  [Fact]
  public void SkipsElementsRemovedWhileWaitingForAPartner() {
    using LifetimeDefinition def = Lifetime.Define();
    var numbers = new ViewableList<int> { 1, 2 };
    var letters = new ViewableList<string>();
    IReadonlyViewableList<(int, string)> pairs = numbers.AsViewable().Zip(letters.AsViewable()).ToViewableList(def.Lifetime);

    Assert.Empty(pairs);
    numbers.Remove(1);
    letters.Add("A");
    Assert.Equal([(2, "A")], pairs);

    letters.Add("B");
    letters.Add("C");
    letters.Remove("B");
    numbers.Add(3);
    Assert.Equal([(2, "A"), (3, "C")], pairs);
  }

  [Fact]
  public void RemovingOneDuplicateEndsOnlyItsPairAndDoesNotReuseItsPartner() {
    using LifetimeDefinition def = Lifetime.Define();
    var numbers = new ViewableList<int> { 1, 1 };
    var letters = new ViewableList<string> { "A", "B" };
    IReadonlyViewableList<(int, string)> pairs = numbers.AsViewable().Zip(letters.AsViewable()).ToViewableList(def.Lifetime);

    Assert.Equal([(1, "A"), (1, "B")], pairs);
    numbers.RemoveAt(0);
    Assert.Equal([(1, "B")], pairs);

    numbers.Add(2);
    Assert.Equal([(1, "B")], pairs);
    letters.Add("C");
    Assert.Equal([(1, "B"), (2, "C")], pairs);
  }

  [Fact]
  public void SelectorReceivesALifetimeThatEndsWhenEitherElementLeaves() {
    using LifetimeDefinition def = Lifetime.Define();
    var numbers = new ViewableList<int> { 1 };
    var letters = new ViewableList<string>();
    var lifetimes = new List<Lifetime>();
    IReadonlyViewableList<string> results = numbers.AsViewable()
      .Zip(letters.AsViewable(), (lifetime, number, letter) => {
        lifetimes.Add(lifetime);
        return $"{number}{letter}";
      })
      .ToViewableList(def.Lifetime);

    Assert.Empty(lifetimes);
    letters.Add("A");
    letters.Add("B");
    numbers.Add(2);
    Assert.Equal(["1A", "2B"], results);
    Assert.Equal(2, lifetimes.Count);
    Assert.All(lifetimes, lifetime => Assert.True(lifetime.IsAlive));

    numbers.Remove(1);
    Assert.Equal(["2B"], results);
    Assert.True(lifetimes[0].IsNotAlive);
    Assert.True(lifetimes[1].IsAlive);

    letters.Remove("B");
    Assert.Empty(results);
    Assert.True(lifetimes[1].IsNotAlive);
  }

  [Fact]
  public void EndingOneObservationLeavesOtherPairsAndPendingElementsIntact() {
    using LifetimeDefinition first = Lifetime.Define();
    using LifetimeDefinition second = Lifetime.Define();
    var numbers = new ViewableList<int> { 1, 2 };
    var letters = new ViewableList<string> { "A" };
    IViewableSource<(int, string)> zipped = numbers.AsViewable().Zip(letters.AsViewable());
    IReadonlyViewableList<(int, string)> firstPairs = zipped.ToViewableList(first.Lifetime);
    IReadonlyViewableList<(int, string)> secondPairs = zipped.ToViewableList(second.Lifetime);

    Assert.Equal([(1, "A")], firstPairs);
    Assert.Equal([(1, "A")], secondPairs);

    first.Terminate();
    Assert.Empty(firstPairs);
    letters.Add("B");
    Assert.Empty(firstPairs);
    Assert.Equal([(1, "A"), (2, "B")], secondPairs);
  }

}

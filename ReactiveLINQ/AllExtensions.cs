using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class AllExtensions {

  /// <summary>Tracks whether every element in the source satisfies the predicate.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property that is <see langword="true"/> if all elements pass the test, including when the source is empty.</returns>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return source.Count(lifetime, x => !predicate(x)).Select(count => count == 0).ToViewableProperty(lifetime);
  }

  /// <summary>Tracks whether every element in the source is <see langword="true"/>.</summary>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the source is empty or contains only <see langword="true"/> values.</returns>
  [Pure]
  public static IReadonlyProperty<bool> All(this IViewableSource<bool> source, Lifetime lifetime) {
    return source.All(lifetime, value => value);
  }

  /// <summary>Tracks whether every element in the source passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps each (lifetime, element) pair to a source of Boolean test results.</param>
  /// <returns>A read-only property that is <see langword="true"/> unless the latest result for a current element is <see langword="false"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="true"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSource<T> source, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return source.Count(lifetime, (lx, x) => predicate(lx, x).Not()).Select(count => count == 0).ToViewableProperty(lifetime);
  }

  /// <summary>Tracks whether every element in the source passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">The function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property that is <see langword="true"/> unless the latest result for a current element is <see langword="false"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="true"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return source.All(lifetime, (_, x) => predicate(x));
  }

  /// <summary>Tracks whether the latest values from all current inner sources are <see langword="true"/>.</summary>
  /// <param name="source">The outer source providing the Boolean sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property that is <see langword="true"/> unless the latest value from any current inner source is <see langword="false"/>.</returns>
  /// <remarks>Inner sources with no value yet are ignored. An empty outer source yields <see langword="true"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> All(this IViewableSource<ISource<bool>> source, Lifetime lifetime) {
    return source.All(lifetime, value => value);
  }

  /// <summary>Tracks whether every element in the list satisfies the predicate.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property that is <see langword="true"/> if all elements pass the test, including when the list is empty.</returns>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().All(lifetime, predicate);
  }

  /// <summary>Tracks whether every element in the list passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps each (lifetime, element) pair to a source of Boolean test results.</param>
  /// <returns>A read-only property that is <see langword="true"/> unless the latest result for a current element is <see langword="false"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="true"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<T> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().All(lifetime, predicate);
  }

  /// <summary>Tracks whether every element in the list passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">The function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property that is <see langword="true"/> unless the latest result for a current element is <see langword="false"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="true"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().All(lifetime, predicate);
  }

  /// <summary>Tracks whether every element in the set satisfies the predicate.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property that is <see langword="true"/> if all elements pass the test, including when the set is empty.</returns>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().All(lifetime, predicate);
  }

  /// <summary>Tracks whether every element in the set passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps each (lifetime, element) pair to a source of Boolean test results.</param>
  /// <returns>A read-only property that is <see langword="true"/> unless the latest result for a current element is <see langword="false"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="true"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<T> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().All(lifetime, predicate);
  }

  /// <summary>Tracks whether every element in the set passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">The function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property that is <see langword="true"/> unless the latest result for a current element is <see langword="false"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="true"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().All(lifetime, predicate);
  }

  /// <summary>Tracks whether every element across the nested sources satisfies the predicate.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property that is <see langword="true"/> if all elements pass the test, including when all nested sources are empty.</returns>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().SelectMany().All(lifetime, predicate);
  }

  /// <summary>Tracks whether every element across the nested sources passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps each (lifetime, element) pair to a source of Boolean test results.</param>
  /// <returns>A read-only property that is <see langword="true"/> unless the latest result for a current element is <see langword="false"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="true"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().All(lifetime, predicate);
  }

  /// <summary>Tracks whether every element across the nested sources passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">The function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property that is <see langword="true"/> unless the latest result for a current element is <see langword="false"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="true"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().All(lifetime, predicate);
  }

  /// <summary>Tracks whether every element across the nested sources satisfies the predicate.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property that is <see langword="true"/> if all elements pass the test, including when all nested sources are empty.</returns>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().SelectMany().All(lifetime, predicate);
  }

  /// <summary>Tracks whether every element across the nested sources passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps each (lifetime, element) pair to a source of Boolean test results.</param>
  /// <returns>A read-only property that is <see langword="true"/> unless the latest result for a current element is <see langword="false"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="true"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().All(lifetime, predicate);
  }

  /// <summary>Tracks whether every element across the nested sources passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">The function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property that is <see langword="true"/> unless the latest result for a current element is <see langword="false"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="true"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().All(lifetime, predicate);
  }

}
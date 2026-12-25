using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class AnyExtensions {

  /// <summary>Tracks whether at least one element in the source satisfies the predicate.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element passes the test and <see langword="false"/> otherwise.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return source.Count(lifetime, predicate).Select(count => count > 0).ToViewableProperty(lifetime);
  }

  /// <summary>Tracks whether at least one element in the source passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps each element's lifetime and the element itself to a source of Boolean test results.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the latest result for at least one current element is <see langword="true"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="false"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSource<T> source, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return source.Count(lifetime, predicate).Select(count => count > 0).ToViewableProperty(lifetime);
  }

  /// <summary>Tracks whether at least one element in the source passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the latest result for at least one current element is <see langword="true"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="false"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return source.Any(lifetime, (_, x) => predicate(x));
  }

  /// <summary>Tracks whether at least one element in the list satisfies the predicate.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element passes the test and <see langword="false"/> otherwise.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether at least one element in the list passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps each element's lifetime and the element itself to a source of Boolean test results.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the latest result for at least one current element is <see langword="true"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="false"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<T> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether at least one element in the list passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the latest result for at least one current element is <see langword="true"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="false"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether at least one element in the set satisfies the predicate.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element passes the test and <see langword="false"/> otherwise.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether at least one element in the set passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps each element's lifetime and the element itself to a source of Boolean test results.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the latest result for at least one current element is <see langword="true"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="false"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<T> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether at least one element in the set passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the latest result for at least one current element is <see langword="true"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="false"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether at least one element in any nested source satisfies the predicate.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element passes the test and <see langword="false"/> otherwise.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether at least one element in any nested source passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps each element's lifetime and the element itself to a source of Boolean test results.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the latest result for at least one current element is <see langword="true"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="false"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether at least one element in any nested source passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the latest result for at least one current element is <see langword="true"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="false"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether at least one element in any nested source satisfies the predicate.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element passes the test and <see langword="false"/> otherwise.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether at least one element in any nested source passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps each element's lifetime and the element itself to a source of Boolean test results.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the latest result for at least one current element is <see langword="true"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="false"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether at least one element in any nested source passes its latest predicate test.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the latest result for at least one current element is <see langword="true"/>.</returns>
  /// <remarks>Elements with no result yet are ignored. An empty input yields <see langword="false"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  /// <summary>Tracks whether the list contains any elements.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property that is <see langword="true"/> when the list contains at least one element.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<T> list, Lifetime lifetime) where T : notnull {
    return list.Any(lifetime, _ => true);
  }

  /// <summary>Tracks whether the set contains any elements.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property that is <see langword="true"/> when the set contains at least one element.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<T> set, Lifetime lifetime) where T : notnull {
    return set.Any(lifetime, _ => true);
  }

  /// <summary>Tracks whether any nested source contains an element.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property that is <see langword="true"/> when at least one nested source is nonempty.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime) where T : notnull {
    return list.Any(lifetime, (T _) => true);
  }

  /// <summary>Tracks whether any nested source contains an element.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property that is <see langword="true"/> when at least one nested source is nonempty.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime) where T : notnull {
    return set.Any(lifetime, (T _) => true);
  }

}
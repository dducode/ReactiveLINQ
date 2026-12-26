using System.Diagnostics.Contracts;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class ZipExtensions {

  /// <summary>Pairs elements in arrival order and projects each pair into a result.</summary>
  /// <typeparam name="T1">The type of the elements in the first source.</typeparam>
  /// <typeparam name="T2">The type of the elements in the second source.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="source">The first source to observe.</param>
  /// <param name="other">The second source to observe.</param>
  /// <param name="resultSelector">A function that receives the pair's lifetime and both elements in source order.</param>
  /// <returns>A view containing one result per pair until either element leaves its source.</returns>
  /// <remarks>
  /// Each arriving element pairs with the oldest unpaired element still present in the other source,
  /// or waits if none is available. Each occurrence participates in at most one pair per observation.
  /// </remarks>
  [Pure]
  public static IViewableSource<T3> Zip<T1, T2, T3>(this IViewableSource<T1> source, IViewableSource<T2> other, Func<Lifetime, T1, T2, T3> resultSelector) {
    return new ZipSource<T1, T2, T3>(source, other, resultSelector);
  }

  /// <summary>Pairs elements from two sources in arrival order.</summary>
  /// <typeparam name="T1">The type of the elements in the first source.</typeparam>
  /// <typeparam name="T2">The type of the elements in the second source.</typeparam>
  /// <param name="source">The first source to observe.</param>
  /// <param name="other">The second source to observe.</param>
  /// <returns>A view of tuples in source order. Each tuple remains present until either element leaves its source.</returns>
  /// <remarks>
  /// Each arriving element pairs with the oldest unpaired element still present in the other source,
  /// or waits if none is available. Each occurrence participates in at most one pair per observation.
  /// </remarks>
  [Pure]
  public static IViewableSource<(T1, T2)> Zip<T1, T2>(this IViewableSource<T1> source, IViewableSource<T2> other) {
    return source.Zip(other, (_, x, y) => (x, y));
  }

}
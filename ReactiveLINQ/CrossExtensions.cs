using JetBrains.Lifetimes;

namespace Linq.Reactive;

/// <summary>Provides methods for forming the Cartesian product of two viewable sources.</summary>
public static class CrossExtensions {

  /// <summary>Projects every pair of elements from two viewable sources.</summary>
  /// <typeparam name="T1">The type of the first source elements.</typeparam>
  /// <typeparam name="T2">The type of the second source elements.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="source">The first source to observe.</param>
  /// <param name="other">The second source to observe.</param>
  /// <param name="composer">A function that receives the pair's lifetime and the two elements in source order.</param>
  /// <returns>A view containing one result per pair for as long as both elements are present.</returns>
  public static IViewableSource<T3> Cross<T1, T2, T3>(this IViewableSource<T1> source, IViewableSource<T2> other, Func<Lifetime, T1, T2, T3> composer) {
    return source.SelectMany((_, _) => other, composer);
  }

  /// <summary>Pairs each element of the first source with every element of the second.</summary>
  /// <typeparam name="T1">The type of the first source elements.</typeparam>
  /// <typeparam name="T2">The type of the second source elements.</typeparam>
  /// <param name="source">The first source to observe.</param>
  /// <param name="other">The second source to observe.</param>
  /// <returns>A view containing one tuple per pair for as long as both elements are present.</returns>
  public static IViewableSource<(T1, T2)> Cross<T1, T2>(this IViewableSource<T1> source, IViewableSource<T2> other) {
    return source.Cross(other, (_, x, y) => (x, y));
  }

}
using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

/// <summary>Provides methods for filtering the initial events of each subscription.</summary>
public static class SkipTakeExtensions {

  /// <summary>Skips the first <paramref name="count"/> events of each subscription.</summary>
  /// <typeparam name="T">The type of the event values.</typeparam>
  /// <param name="source">The event source to observe.</param>
  /// <param name="count">The number of events to skip.</param>
  /// <returns>A source that forwards all subsequent events, or the original source if <paramref name="count"/> is zero or negative.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
  public static ISource<T> Skip<T>(this ISource<T> source, int count) {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (count <= 0)
      return source;

    return new SkipSource<T>(source, count);
  }

  /// <summary>Forwards only the first <paramref name="count"/> events of each subscription.</summary>
  /// <typeparam name="T">The type of the event values.</typeparam>
  /// <param name="source">The event source to observe.</param>
  /// <param name="count">The maximum number of events to forward.</param>
  /// <returns>A source that forwards up to <paramref name="count"/> events, or an empty source if the count is zero or negative.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
  public static ISource<T> Take<T>(this ISource<T> source, int count) {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (count <= 0)
      return EmptySource<T>.Instance;

    return new TakeSource<T>(source, count);
  }

  /// <summary>Skips events until the first value that fails the predicate.</summary>
  /// <typeparam name="T">The type of the event values.</typeparam>
  /// <param name="source">The event source to observe.</param>
  /// <param name="predicate">A function that tests successive values until it first returns <see langword="false"/>.</param>
  /// <returns>A source that forwards the first failing value and all subsequent values for each subscription.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="source"/> or <paramref name="predicate"/> is <see langword="null"/>.</exception>
  public static ISource<T> SkipWhile<T>(this ISource<T> source, Func<T, bool> predicate) {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (predicate == null)
      throw new ArgumentNullException(nameof(predicate));

    return new SkipWhileSource<T>(source, predicate);
  }

  /// <summary>Forwards events until the first value that fails the predicate.</summary>
  /// <typeparam name="T">The type of the event values.</typeparam>
  /// <param name="source">The event source to observe.</param>
  /// <param name="predicate">A function that tests successive values until it first returns <see langword="false"/>.</param>
  /// <returns>A source that forwards only the initial matching values and excludes the first failing value.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="source"/> or <paramref name="predicate"/> is <see langword="null"/>.</exception>
  public static ISource<T> TakeWhile<T>(this ISource<T> source, Func<T, bool> predicate) {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (predicate == null)
      throw new ArgumentNullException(nameof(predicate));

    return new TakeWhileSource<T>(source, predicate);
  }

}
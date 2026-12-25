using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

public static class SkipTakeExtensions {

  public static ISource<T> Skip<T>(this ISource<T> source, int count) {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (count <= 0)
      return source;

    return new SkipSource<T>(source, count);
  }

  public static ISource<T> Take<T>(this ISource<T> source, int count) {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (count <= 0)
      return EmptySource<T>.Instance;

    return new TakeSource<T>(source, count);
  }

  public static ISource<T> SkipWhile<T>(this ISource<T> source, Func<T, bool> predicate) {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (predicate == null)
      throw new ArgumentNullException(nameof(predicate));

    return new SkipWhileSource<T>(source, predicate);
  }

  public static ISource<T> TakeWhile<T>(this ISource<T> source, Func<T, bool> predicate) {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (predicate == null)
      throw new ArgumentNullException(nameof(predicate));

    return new TakeWhileSource<T>(source, predicate);
  }

}
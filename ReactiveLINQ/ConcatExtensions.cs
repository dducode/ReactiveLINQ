using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

/// <summary>Provides methods for observing two sources together.</summary>
public static class ConcatExtensions {

  /// <summary>Forwards events from two sources through one subscription.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="source">The first event source to observe.</param>
  /// <param name="other">The second event source to observe.</param>
  /// <returns>An event source that subscribes to the first source and then the second, forwarding events from both as they arrive.</returns>
  public static ISource<T> Concat<T>(this ISource<T> source, ISource<T> other) {
    return new ConcatSource<T>(source, other);
  }

  /// <summary>Combines two sources into one view, preserving duplicate occurrences.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="source">The first source to observe.</param>
  /// <param name="other">The second source to observe.</param>
  /// <returns>A view that observes the first input and then the second, preserving each element's lifetime.</returns>
  public static IViewableSource<T> Concat<T>(this IViewableSource<T> source, IViewableSource<T> other) {
    return new ConcatViewableSource<T>(source, other);
  }

  /// <summary>Combines two lists into one view, preserving duplicate occurrences.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="list">The first list to observe.</param>
  /// <param name="other">The second list to observe.</param>
  /// <returns>A view that observes the first input and then the second, preserving each element's lifetime.</returns>
  public static IViewableSource<T> Concat<T>(this IViewableList<T> list, IViewableList<T> other) where T : notnull {
    return list.AsViewable().Concat(other.AsViewable());
  }

  /// <summary>Combines two sets into one view, preserving duplicate occurrences.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="set">The first set to observe.</param>
  /// <param name="other">The second set to observe.</param>
  /// <returns>A view that observes the first input and then the second, preserving each element's lifetime.</returns>
  public static IViewableSource<T> Concat<T>(this IViewableSet<T> set, IViewableSet<T> other) where T : notnull {
    return set.AsViewable().Concat(other.AsViewable());
  }

}
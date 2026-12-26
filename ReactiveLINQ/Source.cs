using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

/// <summary>Provides factory methods for event sources.</summary>
public static class Source {

  /// <summary>Returns an event source that never emits a value.</summary>
  /// <typeparam name="T">The type of the event values.</typeparam>
  /// <returns>The shared empty event source for <typeparamref name="T"/>.</returns>
  [Pure]
  public static ISource<T> Empty<T>() {
    return EmptySource<T>.Instance;
  }

}
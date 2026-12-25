using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

/// <summary>Provides methods for adding a value after the initial values of a source.</summary>
public static class AppendExtensions {

  /// <summary>Emits an extra value once per subscription, immediately after subscribing to the source.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="source">The event source to observe.</param>
  /// <param name="value">The value to emit.</param>
  /// <returns>An event source that also forwards all events from the original source.</returns>
  /// <remarks>Further events from the source can still arrive after the extra value.</remarks>
  public static ISource<T> Append<T>(this ISource<T> source, T value) {
    return new AppendSource<T>(source, value);
  }

  /// <summary>Introduces an extra element after observing the source's initial elements.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="value">The element to include.</param>
  /// <returns>A view that includes the extra element for the duration of each observation.</returns>
  /// <remarks>Further elements from the source can still arrive after the extra value.</remarks>
  public static IViewableSource<T> Append<T>(this IViewableSource<T> source, T value) {
    return new AppendViewableSource<T>(source, Lifetime.Eternal, value);
  }

  /// <summary>Introduces an extra element after observing the source's initial elements.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime that limits how long the extra element is present.</param>
  /// <param name="value">The element to include.</param>
  /// <returns>A view that includes the extra element while both the observation and <paramref name="lifetime"/> are active.</returns>
  /// <remarks>Further elements from the source can still arrive after the extra value.</remarks>
  public static IViewableSource<T> Append<T>(this IViewableSource<T> source, Lifetime lifetime, T value) {
    return new AppendViewableSource<T>(source, lifetime, value);
  }

}
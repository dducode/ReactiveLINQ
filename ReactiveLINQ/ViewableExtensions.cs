using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive;

/// <summary>Provides conversions between viewable sources, collections, and properties.</summary>
public static class ViewableExtensions {

  /// <summary>Exposes the elements of a list as a viewable source.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The list to observe.</param>
  /// <returns>A source that tracks each occurrence separately and omits list indices.</returns>
  public static IViewableSource<T> AsViewable<T>(this IViewableList<T> source) where T : notnull {
    return new ListToViewableOperator<T>(source);
  }

  /// <summary>Exposes the elements of a set as a viewable source.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The set to observe.</param>
  /// <returns>A source that tracks each element for as long as it belongs to the set.</returns>
  public static IViewableSource<T> AsViewable<T>(this IViewableSet<T> source) where T : notnull {
    return new SetToViewableOperator<T>(source);
  }

  /// <summary>Exposes the current value of a property as a viewable source.</summary>
  /// <typeparam name="T">The type of the property value.</typeparam>
  /// <param name="property">The property to observe.</param>
  /// <returns>A source that is empty until the property has a value and then tracks one value at a time.</returns>
  /// <remarks>Each change ends the previous value's lifetime and starts a lifetime for the new value.</remarks>
  public static IViewableSource<T> AsViewable<T>(this IReadonlyProperty<T> property) {
    return new PropertyToViewableOperator<T>(property);
  }

  /// <summary>Tracks the most recently observed value in a read-only property.</summary>
  /// <typeparam name="T">The type of the source elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A property that retains the last observed value even after that element leaves the source.</returns>
  /// <remarks>The property is initially unset if the source is empty. Check <c>Maybe.HasValue</c> before reading <c>Value</c>.</remarks>
  [Pure]
  public static IReadonlyProperty<T> ToViewableProperty<T>(this IViewableSource<T> source, Lifetime lifetime) {
    return new ViewableToPropertyOperator<T>(source, lifetime);
  }

  /// <summary>Tracks the current elements of a source in a read-only list.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation. Ending it clears the list.</param>
  /// <returns>A list of active occurrences in the order they were observed, including duplicates.</returns>
  [Pure]
  public static IReadonlyViewableList<T> ToViewableList<T>(this IViewableSource<T> source, Lifetime lifetime) where T : notnull {
    return new ViewableToListOperator<T>(source, lifetime);
  }

  /// <summary>Tracks the distinct elements of a source in a read-only set.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation. Ending it clears the set.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A set that retains each value until the last equal occurrence leaves the source.</returns>
  [Pure]
  public static IReadonlyViewableSet<T> ToViewableSet<T>(this IViewableSource<T> source, Lifetime lifetime, IEqualityComparer<T>? comparer = null) where T : notnull {
    return new ViewableToSetOperator<T>(source, lifetime, comparer ?? EqualityComparer<T>.Default);
  }

}
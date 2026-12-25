using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

/// <summary>Provides observable membership and equality tests.</summary>
public static class ContainsExtensions {

  /// <summary>Tracks whether the source contains the specified value.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The value to compare against.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element matches.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSource<T> source, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    comparer ??= EqualityComparer<T>.Default;
    return source.Any(lifetime, x => comparer.Equals(x, element));
  }

  /// <summary>Tracks whether the current property value equals the specified value.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="property">The property to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The value to compare against.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the property has a matching value.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Equals<T>(this IReadonlyProperty<T> property, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return property.AsViewable().Contains(lifetime, element, comparer);
  }

  /// <summary>Tracks whether the list contains the specified value.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The value to compare against.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element matches.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableList<T> list, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().Contains(lifetime, element, comparer);
  }

  /// <summary>Tracks whether the set contains the specified value.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The value to compare against.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element matches.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSet<T> set, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return set.AsViewable().Contains(lifetime, element, comparer);
  }

  /// <summary>Tracks whether any nested source contains the specified value.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The value to compare against.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element matches.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().SelectMany().Contains(lifetime, element, comparer);
  }

  /// <summary>Tracks whether any nested source contains the specified value.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The value to compare against.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element matches.</returns>
  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return set.AsViewable().SelectMany().Contains(lifetime, element, comparer);
  }

  /// <summary>Tracks whether the source contains a value supplied by an event source.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The source of comparison values.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element matches the latest comparison value it received.</returns>
  /// <remarks>Each new element gets its own subscription to <paramref name="element"/> and can match after the first emission.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSource<T> source, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    comparer ??= EqualityComparer<T>.Default;
    return source.Any(lifetime, x => element.Select(y => comparer.Equals(x, y)));
  }

  /// <summary>Tracks whether the current property value equals a value supplied by an event source.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="property">The property to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The source of comparison values.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if the current property value matches the latest comparison value received for it.</returns>
  /// <remarks>Each new property value starts a fresh subscription to <paramref name="element"/>. The result is <see langword="false"/> until that subscription receives a value.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Equals<T>(this IReadonlyProperty<T> property, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return property.AsViewable().Contains(lifetime, element, comparer);
  }

  /// <summary>Tracks whether the list contains a value supplied by an event source.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The source of comparison values.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element matches the latest comparison value it received.</returns>
  /// <remarks>Each new element gets its own subscription to <paramref name="element"/> and can match after the first emission.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableList<T> list, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().Contains(lifetime, element, comparer);
  }

  /// <summary>Tracks whether the set contains a value supplied by an event source.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The source of comparison values.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element matches the latest comparison value it received.</returns>
  /// <remarks>Each new element gets its own subscription to <paramref name="element"/> and can match after the first emission.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSet<T> set, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return set.AsViewable().Contains(lifetime, element, comparer);
  }

  /// <summary>Tracks whether any nested source contains a value supplied by an event source.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The source of comparison values.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element matches the latest comparison value it received.</returns>
  /// <remarks>Each new element gets its own subscription to <paramref name="element"/> and can match after the first emission.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().SelectMany().Contains(lifetime, element, comparer);
  }

  /// <summary>Tracks whether any nested source contains a value supplied by an event source.</summary>
  /// <typeparam name="T">The type of the values to compare.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="element">The source of comparison values.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A read-only property that is <see langword="true"/> if at least one current element matches the latest comparison value it received.</returns>
  /// <remarks>Each new element gets its own subscription to <paramref name="element"/> and can match after the first emission.</remarks>
  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return set.AsViewable().SelectMany().Contains(lifetime, element, comparer);
  }

}
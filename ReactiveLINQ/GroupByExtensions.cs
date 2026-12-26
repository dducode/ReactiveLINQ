using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class GroupByExtensions {

  /// <summary>Groups projected values by key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a group key.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a value for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, TValue>> GroupBy<T, TKey, TValue>(
    this IViewableSource<T> source,
    Func<Lifetime, T, TKey> keySelector,
    Func<Lifetime, T, TValue> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where T : notnull
    where TKey : notnull
    where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return new GroupBySource<T, TKey, TValue>(source, keySelector, valueSelector, comparer ?? EqualityComparer<TKey>.Default);
  }

  /// <summary>Groups projected values by key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps each element to a group key.</param>
  /// <param name="valueSelector">Maps each element to a value for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, TValue>> GroupBy<T, TKey, TValue>(
    this IViewableSource<T> source,
    Func<T, TKey> keySelector,
    Func<T, TValue> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where T : notnull
    where TKey : notnull
    where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return source.GroupBy((_, k) => keySelector(k), (_, v) => valueSelector(v), comparer);
  }

  /// <summary>Creates one result per key from the projected values in each group.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <typeparam name="TResult">The type of the result for each group.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a group key.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a value for the group.</param>
  /// <param name="resultSelector">Creates a result once per group from its lifetime, key, and viewable values.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result per group until its last value leaves.</returns>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<TResult> GroupBy<T, TKey, TValue, TResult>(
    this IViewableSource<T> source,
    Func<Lifetime, T, TKey> keySelector,
    Func<Lifetime, T, TValue> valueSelector,
    Func<Lifetime, TKey, IViewableSource<TValue>, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where T : notnull
    where TValue : notnull {
    if (resultSelector == null)
      throw new ArgumentNullException(nameof(resultSelector));

    return source.GroupBy(keySelector, valueSelector, comparer).Select((groupLifetime, grouping) => resultSelector(groupLifetime, grouping.Key, grouping));
  }

  /// <summary>Creates one result per key from the projected values in each group.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <typeparam name="TResult">The type of the result for each group.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps each element to a group key.</param>
  /// <param name="valueSelector">Maps each element to a value for the group.</param>
  /// <param name="resultSelector">Creates a result once per group from its key and viewable values.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result per group until its last value leaves.</returns>
  /// <exception cref="ArgumentNullException">The source or result selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<TResult> GroupBy<T, TKey, TValue, TResult>(
    this IViewableSource<T> source,
    Func<T, TKey> keySelector,
    Func<T, TValue> valueSelector,
    Func<TKey, IViewableSource<TValue>, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where T : notnull
    where TValue : notnull {
    if (resultSelector == null)
      throw new ArgumentNullException(nameof(resultSelector));

    return source.GroupBy((_, k) => keySelector(k), (_, v) => valueSelector(v), comparer).Select(grouping => resultSelector(grouping.Key, grouping));
  }

  /// <summary>Groups elements by key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a group key.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <exception cref="ArgumentNullException">The source or key selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, T>> GroupBy<T, TKey>(this IViewableSource<T> source, Func<Lifetime, T, TKey> keySelector, IEqualityComparer<TKey>? comparer = null)
    where T : notnull
    where TKey : notnull {
    return source.GroupBy(keySelector, (_, x) => x, comparer);
  }

  /// <summary>Groups elements by key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps each element to a group key.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <exception cref="ArgumentNullException">The source is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, T>> GroupBy<T, TKey>(this IViewableSource<T> source, Func<T, TKey> keySelector, IEqualityComparer<TKey>? comparer = null)
    where T : notnull
    where TKey : notnull {
    return source.GroupBy((_, k) => keySelector(k), comparer);
  }

  /// <summary>Groups projected values by each element's latest key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a source of group keys.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a value for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <remarks>An element joins a group on its first key and moves when the key changes.</remarks>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, TValue>> GroupBy<T, TKey, TValue>(
    this IViewableSource<T> source,
    Func<Lifetime, T, ISource<TKey>> keySelector,
    Func<Lifetime, T, TValue> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return new GroupByViewableKeySource<T, TKey, TValue>(source, keySelector, valueSelector, comparer ?? EqualityComparer<TKey>.Default);
  }

  /// <summary>Groups projected values by each element's latest key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps each element to a source of group keys.</param>
  /// <param name="valueSelector">Maps each element to a value for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <remarks>An element joins a group on its first key and moves when the key changes.</remarks>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, TValue>> GroupBy<T, TKey, TValue>(
    this IViewableSource<T> source,
    Func<T, ISource<TKey>> keySelector,
    Func<T, TValue> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return source.GroupBy((_, k) => keySelector(k), (_, v) => valueSelector(v), comparer);
  }

  /// <summary>Creates one result per group as elements move between keys.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <typeparam name="TResult">The type of the result for each group.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a source of group keys.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a value for the group.</param>
  /// <param name="resultSelector">Creates a result once per group from its lifetime, key, and viewable values.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result per group until its last value leaves.</returns>
  /// <remarks>An element joins a group on its first key and moves when the key changes.</remarks>
  /// <exception cref="ArgumentNullException">The source, key selector, or value selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<TResult> GroupBy<T, TKey, TValue, TResult>(
    this IViewableSource<T> source,
    Func<Lifetime, T, ISource<TKey>> keySelector,
    Func<Lifetime, T, TValue> valueSelector,
    Func<Lifetime, TKey, IViewableSource<TValue>, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return source.GroupBy(keySelector, valueSelector, comparer).Select((groupLifetime, grouping) => resultSelector(groupLifetime, grouping.Key, grouping));
  }

  /// <summary>Creates one result per group as elements move between keys.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <typeparam name="TResult">The type of the result for each group.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps each element to a source of group keys.</param>
  /// <param name="valueSelector">Maps each element to a value for the group.</param>
  /// <param name="resultSelector">Creates a result once per group from its key and viewable values.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result per group until its last value leaves.</returns>
  /// <remarks>An element joins a group on its first key and moves when the key changes.</remarks>
  /// <exception cref="ArgumentNullException">The source, key selector, or value selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<TResult> GroupBy<T, TKey, TValue, TResult>(
    this IViewableSource<T> source,
    Func<T, ISource<TKey>> keySelector,
    Func<T, TValue> valueSelector,
    Func<TKey, IViewableSource<TValue>, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return source.GroupBy(keySelector, valueSelector, comparer).Select(grouping => resultSelector(grouping.Key, grouping));
  }

  /// <summary>Groups elements by each element's latest key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a source of group keys.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <remarks>An element joins a group on its first key and moves when the key changes.</remarks>
  /// <exception cref="ArgumentNullException">The source or key selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, T>> GroupBy<T, TKey>(this IViewableSource<T> source, Func<Lifetime, T, ISource<TKey>> keySelector, IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where T : notnull {
    return source.GroupBy(keySelector, (_, x) => x, comparer);
  }

  /// <summary>Groups elements by each element's latest key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps each element to a source of group keys.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <remarks>An element joins a group on its first key and moves when the key changes.</remarks>
  /// <exception cref="ArgumentNullException">The source is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, T>> GroupBy<T, TKey>(this IViewableSource<T> source, Func<T, ISource<TKey>> keySelector, IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where T : notnull {
    return source.GroupBy((_, k) => keySelector(k), comparer);
  }

  /// <summary>Groups the latest values by key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a group key.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a source of values for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <remarks>Each element contributes its latest value after the first emission.</remarks>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, TValue>> GroupBy<T, TKey, TValue>(
    this IViewableSource<T> source,
    Func<Lifetime, T, TKey> keySelector,
    Func<Lifetime, T, ISource<TValue>> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return new GroupByViewableValueSource<T, TKey, TValue>(source, keySelector, valueSelector, comparer ?? EqualityComparer<TKey>.Default);
  }

  /// <summary>Groups the latest values by key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps each element to a group key.</param>
  /// <param name="valueSelector">Maps each element to a source of values for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <remarks>Each element contributes its latest value after the first emission.</remarks>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, TValue>> GroupBy<T, TKey, TValue>(
    this IViewableSource<T> source,
    Func<T, TKey> keySelector,
    Func<T, ISource<TValue>> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return source.GroupBy((_, k) => keySelector(k), (_, v) => valueSelector(v), comparer);
  }

  /// <summary>Groups the latest values by key and projects each group.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <typeparam name="TResult">The type of the result for each group.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a group key.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a source of values for the group.</param>
  /// <param name="resultSelector">Creates a result once per group from its lifetime, key, and viewable values.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result per group until its last value leaves.</returns>
  /// <remarks>Each element contributes its latest value after the first emission.</remarks>
  /// <exception cref="ArgumentNullException">The source, key selector, or value selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<TResult> GroupBy<T, TKey, TValue, TResult>(
    this IViewableSource<T> source,
    Func<Lifetime, T, TKey> keySelector,
    Func<Lifetime, T, ISource<TValue>> valueSelector,
    Func<Lifetime, TKey, IViewableSource<TValue>, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return source.GroupBy(keySelector, valueSelector, comparer).Select((groupLifetime, grouping) => resultSelector(groupLifetime, grouping.Key, grouping));
  }

  /// <summary>Groups the latest values by key and projects each group.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <typeparam name="TResult">The type of the result for each group.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps each element to a group key.</param>
  /// <param name="valueSelector">Maps each element to a source of values for the group.</param>
  /// <param name="resultSelector">Creates a result once per group from its key and viewable values.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result per group until its last value leaves.</returns>
  /// <remarks>Each element contributes its latest value after the first emission.</remarks>
  /// <exception cref="ArgumentNullException">The source, key selector, or value selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<TResult> GroupBy<T, TKey, TValue, TResult>(
    this IViewableSource<T> source,
    Func<T, TKey> keySelector,
    Func<T, ISource<TValue>> valueSelector,
    Func<TKey, IViewableSource<TValue>, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return source.GroupBy(keySelector, valueSelector, comparer).Select(grouping => resultSelector(grouping.Key, grouping));
  }

  /// <summary>Groups the latest values by each element's latest key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a source of group keys.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a source of values for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <remarks>Each element starts contributing after both its key and value sources emit. A key change moves its latest value to the new group.</remarks>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, TValue>> GroupBy<T, TKey, TValue>(
    this IViewableSource<T> source,
    Func<Lifetime, T, ISource<TKey>> keySelector,
    Func<Lifetime, T, ISource<TValue>> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return new GroupByViewableSource<T, TKey, TValue>(source, keySelector, valueSelector, comparer ?? EqualityComparer<TKey>.Default);
  }

  /// <summary>Groups the latest values by each element's latest key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps each element to a source of group keys.</param>
  /// <param name="valueSelector">Maps each element to a source of values for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view of nonempty groups. Each group ends when its last value leaves.</returns>
  /// <remarks>Each element starts contributing after both its key and value sources emit. A key change moves its latest value to the new group.</remarks>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<IViewableGrouping<TKey, TValue>> GroupBy<T, TKey, TValue>(
    this IViewableSource<T> source,
    Func<T, ISource<TKey>> keySelector,
    Func<T, ISource<TValue>> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return source.GroupBy((_, k) => keySelector(k), (_, v) => valueSelector(v), comparer);
  }

  /// <summary>Groups the latest values by each element's latest key and projects each group.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <typeparam name="TResult">The type of the result for each group.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a source of group keys.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a source of values for the group.</param>
  /// <param name="resultSelector">Creates a result once per group from its lifetime, key, and viewable values.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result per group until its last value leaves.</returns>
  /// <remarks>Each element starts contributing after both its key and value sources emit. A key change moves its latest value to the new group.</remarks>
  /// <exception cref="ArgumentNullException">The source, key selector, or value selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<TResult> GroupBy<T, TKey, TValue, TResult>(
    this IViewableSource<T> source,
    Func<Lifetime, T, ISource<TKey>> keySelector,
    Func<Lifetime, T, ISource<TValue>> valueSelector,
    Func<Lifetime, TKey, IViewableSource<TValue>, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return source.GroupBy(keySelector, valueSelector, comparer).Select((groupLifetime, grouping) => resultSelector(groupLifetime, grouping.Key, grouping));
  }

  /// <summary>Groups the latest values by each element's latest key and projects each group.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <typeparam name="TResult">The type of the result for each group.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="keySelector">Maps each element to a source of group keys.</param>
  /// <param name="valueSelector">Maps each element to a source of values for the group.</param>
  /// <param name="resultSelector">Creates a result once per group from its key and viewable values.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result per group until its last value leaves.</returns>
  /// <remarks>Each element starts contributing after both its key and value sources emit. A key change moves its latest value to the new group.</remarks>
  /// <exception cref="ArgumentNullException">The source, key selector, or value selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableSource<TResult> GroupBy<T, TKey, TValue, TResult>(
    this IViewableSource<T> source,
    Func<T, ISource<TKey>> keySelector,
    Func<T, ISource<TValue>> valueSelector,
    Func<TKey, IViewableSource<TValue>, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where TValue : notnull {
    if (source == null)
      throw new ArgumentNullException(nameof(source));
    if (keySelector == null)
      throw new ArgumentNullException(nameof(keySelector));
    if (valueSelector == null)
      throw new ArgumentNullException(nameof(valueSelector));

    return source.GroupBy(keySelector, valueSelector, comparer).Select(grouping => resultSelector(grouping.Key, grouping));
  }

  /// <summary>Indexes the current groups by key for the duration of the observation.</summary>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="grouping">The source of groups with distinct keys.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A lookup that notifies subscribers when a group appears or its lifetime ends.</returns>
  [Pure]
  public static IViewableLookup<TKey, TValue> ToLookup<TKey, TValue>(this IViewableSource<IViewableGrouping<TKey, TValue>> grouping, Lifetime lifetime) where TKey : notnull {
    var dest = new ViewableLookup<TKey, TValue>();

    grouping.View(lifetime, (groupLifetime, group) => {
      groupLifetime.Bracket(() => dest.Add(group), () => dest.Remove(group));
    });

    return dest;
  }

  /// <summary>Builds a lookup of projected values by key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="lifetime">The lifetime of the lookup observation.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a group key.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a value for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A lookup of nonempty groups that notifies subscribers when groups are added or removed.</returns>
  /// <remarks>The lookup indexes the resulting group keys using default equality.</remarks>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableLookup<TKey, TValue> ToLookup<T, TKey, TValue>(
    this IViewableSource<T> source,
    Lifetime lifetime,
    Func<Lifetime, T, TKey> keySelector,
    Func<Lifetime, T, TValue> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where T : notnull
    where TKey : notnull
    where TValue : notnull {
    return source.GroupBy(keySelector, valueSelector, comparer).ToLookup(lifetime);
  }

  /// <summary>Builds a lookup of projected values by each element's latest key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="lifetime">The lifetime of the lookup observation.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a source of group keys.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a value for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A lookup of nonempty groups that notifies subscribers when groups are added or removed.</returns>
  /// <remarks>An element joins a group on its first key and moves when the key changes. The lookup indexes the resulting group keys using default equality.</remarks>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableLookup<TKey, TValue> ToLookup<T, TKey, TValue>(
    this IViewableSource<T> source,
    Lifetime lifetime,
    Func<Lifetime, T, ISource<TKey>> keySelector,
    Func<Lifetime, T, TValue> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where T : notnull
    where TKey : notnull
    where TValue : notnull {
    return source.GroupBy(keySelector, valueSelector, comparer).ToLookup(lifetime);
  }

  /// <summary>Builds a lookup of the latest values by key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="lifetime">The lifetime of the lookup observation.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a group key.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a source of values for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A lookup of nonempty groups that notifies subscribers when groups are added or removed.</returns>
  /// <remarks>Each element contributes its latest value after the first emission. The lookup indexes the resulting group keys using default equality.</remarks>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableLookup<TKey, TValue> ToLookup<T, TKey, TValue>(
    this IViewableSource<T> source,
    Lifetime lifetime,
    Func<Lifetime, T, TKey> keySelector,
    Func<Lifetime, T, ISource<TValue>> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where T : notnull
    where TKey : notnull
    where TValue : notnull {
    return source.GroupBy(keySelector, valueSelector, comparer).ToLookup(lifetime);
  }

  /// <summary>Builds a lookup of the latest values by each element's latest key.</summary>
  /// <typeparam name="T">The type of the input elements.</typeparam>
  /// <typeparam name="TKey">The type of the group keys.</typeparam>
  /// <typeparam name="TValue">The type of the grouped values.</typeparam>
  /// <param name="source">The source to group.</param>
  /// <param name="lifetime">The lifetime of the lookup observation.</param>
  /// <param name="keySelector">Maps an element's lifetime and value to a source of group keys.</param>
  /// <param name="valueSelector">Maps an element's lifetime and value to a source of values for the group.</param>
  /// <param name="comparer">The comparer for grouping keys, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A lookup of nonempty groups that notifies subscribers when groups are added or removed.</returns>
  /// <remarks>Each element starts contributing after both its key and value sources emit. A key change moves its latest value to the new group. The lookup indexes the resulting group keys using default equality.</remarks>
  /// <exception cref="ArgumentNullException">The source or a selector is <see langword="null"/>.</exception>
  [Pure]
  public static IViewableLookup<TKey, TValue> ToLookup<T, TKey, TValue>(
    this IViewableSource<T> source,
    Lifetime lifetime,
    Func<Lifetime, T, ISource<TKey>> keySelector,
    Func<Lifetime, T, ISource<TValue>> valueSelector,
    IEqualityComparer<TKey>? comparer = null)
    where T : notnull
    where TKey : notnull
    where TValue : notnull {
    return source.GroupBy(keySelector, valueSelector, comparer).ToLookup(lifetime);
  }

}
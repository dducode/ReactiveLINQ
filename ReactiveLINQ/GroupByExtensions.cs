using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class GroupByExtensions {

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

  public static IViewableSource<IViewableGrouping<TKey, T>> GroupBy<T, TKey>(this IViewableSource<T> source, Func<Lifetime, T, TKey> keySelector, IEqualityComparer<TKey>? comparer = null)
    where T : notnull
    where TKey : notnull {
    return source.GroupBy(keySelector, (_, x) => x, comparer);
  }

  public static IViewableSource<IViewableGrouping<TKey, T>> GroupBy<T, TKey>(this IViewableSource<T> source, Func<T, TKey> keySelector, IEqualityComparer<TKey>? comparer = null)
    where T : notnull
    where TKey : notnull {
    return source.GroupBy((_, k) => keySelector(k), comparer);
  }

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

  public static IViewableSource<IViewableGrouping<TKey, T>> GroupBy<T, TKey>(this IViewableSource<T> source, Func<Lifetime, T, ISource<TKey>> keySelector, IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where T : notnull {
    return source.GroupBy(keySelector, (_, x) => x, comparer);
  }

  public static IViewableSource<IViewableGrouping<TKey, T>> GroupBy<T, TKey>(this IViewableSource<T> source, Func<T, ISource<TKey>> keySelector, IEqualityComparer<TKey>? comparer = null)
    where TKey : notnull
    where T : notnull {
    return source.GroupBy((_, k) => keySelector(k), comparer);
  }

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

  [Pure]
  public static IViewableLookup<TKey, TValue> ToLookup<TKey, TValue>(this IViewableSource<IViewableGrouping<TKey, TValue>> grouping, Lifetime lifetime) where TKey : notnull {
    var dest = new ViewableLookup<TKey, TValue>();

    grouping.View(lifetime, (groupLifetime, group) => {
      groupLifetime.Bracket(() => dest.Add(group), () => dest.Remove(group));
    });

    return dest;
  }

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
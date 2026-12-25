using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class JoinExtensions {

  public static IViewableSource<TResult> Join<TOuter, TInner, TKey, TResult>(
    this IViewableSource<TOuter> outer,
    IViewableSource<TInner> inner,
    Func<Lifetime, TOuter, TKey> outerKeySelector,
    Func<Lifetime, TInner, TKey> innerKeySelector,
    Func<Lifetime, TOuter, TInner, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TOuter : notnull
    where TInner : notnull {
    if (outer == null)
      throw new ArgumentNullException(nameof(outer));
    if (inner == null)
      throw new ArgumentNullException(nameof(inner));
    if (outerKeySelector == null)
      throw new ArgumentNullException(nameof(outerKeySelector));
    if (innerKeySelector == null)
      throw new ArgumentNullException(nameof(innerKeySelector));
    if (resultSelector == null)
      throw new ArgumentNullException(nameof(resultSelector));

    return new JoinSource<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer ?? EqualityComparer<TKey>.Default);
  }

  public static IViewableSource<TResult> Join<TOuter, TInner, TKey, TResult>(
    this IViewableSource<TOuter> outer,
    IViewableSource<TInner> inner,
    Func<TOuter, TKey> outerKeySelector,
    Func<TInner, TKey> innerKeySelector,
    Func<TOuter, TInner, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TOuter : notnull
    where TInner : notnull {
    if (outerKeySelector == null)
      throw new ArgumentNullException(nameof(outerKeySelector));
    if (innerKeySelector == null)
      throw new ArgumentNullException(nameof(innerKeySelector));
    if (resultSelector == null)
      throw new ArgumentNullException(nameof(resultSelector));

    return outer.Join(inner, (_, x) => outerKeySelector(x), (_, y) => innerKeySelector(y), (_, x, y) => resultSelector(x, y), comparer);
  }

  public static IViewableSource<TResult> Join<TOuter, TInner, TKey, TResult>(
    this IViewableSource<TOuter> outer,
    IViewableSource<TInner> inner,
    Func<Lifetime, TOuter, ISource<TKey>> outerKeySelector,
    Func<Lifetime, TInner, TKey> innerKeySelector,
    Func<Lifetime, TOuter, TInner, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TOuter : notnull
    where TInner : notnull {
    if (outer == null)
      throw new ArgumentNullException(nameof(outer));
    if (inner == null)
      throw new ArgumentNullException(nameof(inner));
    if (outerKeySelector == null)
      throw new ArgumentNullException(nameof(outerKeySelector));
    if (innerKeySelector == null)
      throw new ArgumentNullException(nameof(innerKeySelector));
    if (resultSelector == null)
      throw new ArgumentNullException(nameof(resultSelector));

    return new JoinViewableOuterKeySource<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer ?? EqualityComparer<TKey>.Default);
  }

  public static IViewableSource<TResult> Join<TOuter, TInner, TKey, TResult>(
    this IViewableSource<TOuter> outer,
    IViewableSource<TInner> inner,
    Func<TOuter, ISource<TKey>> outerKeySelector,
    Func<TInner, TKey> innerKeySelector,
    Func<TOuter, TInner, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TOuter : notnull
    where TInner : notnull {
    if (outer == null)
      throw new ArgumentNullException(nameof(outer));
    if (inner == null)
      throw new ArgumentNullException(nameof(inner));
    if (outerKeySelector == null)
      throw new ArgumentNullException(nameof(outerKeySelector));
    if (innerKeySelector == null)
      throw new ArgumentNullException(nameof(innerKeySelector));
    if (resultSelector == null)
      throw new ArgumentNullException(nameof(resultSelector));

    return outer.Join(inner, (_, x) => outerKeySelector(x), (_, y) => innerKeySelector(y), (_, x, y) => resultSelector(x, y), comparer);
  }

  public static IViewableSource<TResult> Join<TOuter, TInner, TKey, TResult>(
    this IViewableSource<TOuter> outer,
    IViewableSource<TInner> inner,
    Func<Lifetime, TOuter, TKey> outerKeySelector,
    Func<Lifetime, TInner, ISource<TKey>> innerKeySelector,
    Func<Lifetime, TOuter, TInner, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TOuter : notnull
    where TInner : notnull {
    if (outer == null)
      throw new ArgumentNullException(nameof(outer));
    if (inner == null)
      throw new ArgumentNullException(nameof(inner));
    if (outerKeySelector == null)
      throw new ArgumentNullException(nameof(outerKeySelector));
    if (innerKeySelector == null)
      throw new ArgumentNullException(nameof(innerKeySelector));
    if (resultSelector == null)
      throw new ArgumentNullException(nameof(resultSelector));

    return new JoinViewableInnerKeySource<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer ?? EqualityComparer<TKey>.Default);
  }

  public static IViewableSource<TResult> Join<TOuter, TInner, TKey, TResult>(
    this IViewableSource<TOuter> outer,
    IViewableSource<TInner> inner,
    Func<TOuter, TKey> outerKeySelector,
    Func<TInner, ISource<TKey>> innerKeySelector,
    Func<TOuter, TInner, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TOuter : notnull
    where TInner : notnull {
    if (outer == null)
      throw new ArgumentNullException(nameof(outer));
    if (inner == null)
      throw new ArgumentNullException(nameof(inner));
    if (outerKeySelector == null)
      throw new ArgumentNullException(nameof(outerKeySelector));
    if (innerKeySelector == null)
      throw new ArgumentNullException(nameof(innerKeySelector));
    if (resultSelector == null)
      throw new ArgumentNullException(nameof(resultSelector));

    return outer.Join(inner, (_, x) => outerKeySelector(x), (_, y) => innerKeySelector(y), (_, x, y) => resultSelector(x, y), comparer);
  }

  public static IViewableSource<TResult> Join<TOuter, TInner, TKey, TResult>(
    this IViewableSource<TOuter> outer,
    IViewableSource<TInner> inner,
    Func<Lifetime, TOuter, ISource<TKey>> outerKeySelector,
    Func<Lifetime, TInner, ISource<TKey>> innerKeySelector,
    Func<Lifetime, TOuter, TInner, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TOuter : notnull
    where TInner : notnull {
    if (outer == null)
      throw new ArgumentNullException(nameof(outer));
    if (inner == null)
      throw new ArgumentNullException(nameof(inner));
    if (outerKeySelector == null)
      throw new ArgumentNullException(nameof(outerKeySelector));
    if (innerKeySelector == null)
      throw new ArgumentNullException(nameof(innerKeySelector));
    if (resultSelector == null)
      throw new ArgumentNullException(nameof(resultSelector));

    return new JoinViewableKeysSource<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer ?? EqualityComparer<TKey>.Default);
  }

  public static IViewableSource<TResult> Join<TOuter, TInner, TKey, TResult>(
    this IViewableSource<TOuter> outer,
    IViewableSource<TInner> inner,
    Func<TOuter, ISource<TKey>> outerKeySelector,
    Func<TInner, ISource<TKey>> innerKeySelector,
    Func<TOuter, TInner, TResult> resultSelector,
    IEqualityComparer<TKey>? comparer = null)
    where TOuter : notnull
    where TInner : notnull {
    if (outer == null)
      throw new ArgumentNullException(nameof(outer));
    if (inner == null)
      throw new ArgumentNullException(nameof(inner));
    if (outerKeySelector == null)
      throw new ArgumentNullException(nameof(outerKeySelector));
    if (innerKeySelector == null)
      throw new ArgumentNullException(nameof(innerKeySelector));
    if (resultSelector == null)
      throw new ArgumentNullException(nameof(resultSelector));

    return outer.Join(inner, (_, x) => outerKeySelector(x), (_, y) => innerKeySelector(y), (_, x, y) => resultSelector(x, y), comparer);
  }

}
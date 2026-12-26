using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class JoinExtensions {

  /// <summary>Joins elements of two sources by key equality.</summary>
  /// <typeparam name="TOuter">The type of the outer elements.</typeparam>
  /// <typeparam name="TInner">The type of the inner elements.</typeparam>
  /// <typeparam name="TKey">The type of the join keys.</typeparam>
  /// <typeparam name="TResult">The type of the projected results.</typeparam>
  /// <param name="outer">The outer source to observe.</param>
  /// <param name="inner">The inner source to observe.</param>
  /// <param name="outerKeySelector">Maps the pair's lifetime and the outer element to a key.</param>
  /// <param name="innerKeySelector">Maps the pair's lifetime and the inner element to a key.</param>
  /// <param name="resultSelector">Creates a result from the match's lifetime, the outer element, and the inner element.</param>
  /// <param name="comparer">The key comparer, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result for each pair of current elements whose keys match.</returns>
  /// <remarks>The key selectors run once per pair. Removing either element ends the lifetime of the result.</remarks>
  /// <exception cref="ArgumentNullException">Either source or any selector is <see langword="null"/>.</exception>
  [Pure]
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

  /// <summary>Joins elements of two sources by key equality.</summary>
  /// <typeparam name="TOuter">The type of the outer elements.</typeparam>
  /// <typeparam name="TInner">The type of the inner elements.</typeparam>
  /// <typeparam name="TKey">The type of the join keys.</typeparam>
  /// <typeparam name="TResult">The type of the projected results.</typeparam>
  /// <param name="outer">The outer source to observe.</param>
  /// <param name="inner">The inner source to observe.</param>
  /// <param name="outerKeySelector">Maps the outer element to a key.</param>
  /// <param name="innerKeySelector">Maps the inner element to a key.</param>
  /// <param name="resultSelector">Creates a result from the matching outer and inner elements.</param>
  /// <param name="comparer">The key comparer, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result for each pair of current elements whose keys match.</returns>
  /// <remarks>The key selectors run once per pair. Removing either element ends the lifetime of the result.</remarks>
  /// <exception cref="ArgumentNullException">Either source or any selector is <see langword="null"/>.</exception>
  [Pure]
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

  /// <summary>Joins elements with equal keys and tracks key changes in the outer source.</summary>
  /// <typeparam name="TOuter">The type of the outer elements.</typeparam>
  /// <typeparam name="TInner">The type of the inner elements.</typeparam>
  /// <typeparam name="TKey">The type of the join keys.</typeparam>
  /// <typeparam name="TResult">The type of the projected results.</typeparam>
  /// <param name="outer">The outer source to observe.</param>
  /// <param name="inner">The inner source to observe.</param>
  /// <param name="outerKeySelector">Maps the pair's lifetime and the outer element to a source of keys.</param>
  /// <param name="innerKeySelector">Maps the pair's lifetime and the inner element to a key.</param>
  /// <param name="resultSelector">Creates a result from the match's lifetime, the outer element, and the inner element.</param>
  /// <param name="comparer">The key comparer, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result for each pair of current elements whose keys match.</returns>
  /// <remarks>Matching starts once both keys are available. Each key emission ends the previous match and creates a new result if the keys compare equal.</remarks>
  /// <exception cref="ArgumentNullException">Either source or any selector is <see langword="null"/>.</exception>
  [Pure]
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

  /// <summary>Joins elements with equal keys and tracks key changes in the outer source.</summary>
  /// <typeparam name="TOuter">The type of the outer elements.</typeparam>
  /// <typeparam name="TInner">The type of the inner elements.</typeparam>
  /// <typeparam name="TKey">The type of the join keys.</typeparam>
  /// <typeparam name="TResult">The type of the projected results.</typeparam>
  /// <param name="outer">The outer source to observe.</param>
  /// <param name="inner">The inner source to observe.</param>
  /// <param name="outerKeySelector">Maps the outer element to a source of keys.</param>
  /// <param name="innerKeySelector">Maps the inner element to a key.</param>
  /// <param name="resultSelector">Creates a result from the matching outer and inner elements.</param>
  /// <param name="comparer">The key comparer, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result for each pair of current elements whose keys match.</returns>
  /// <remarks>Matching starts once both keys are available. Each key emission ends the previous match and creates a new result if the keys compare equal.</remarks>
  /// <exception cref="ArgumentNullException">Either source or any selector is <see langword="null"/>.</exception>
  [Pure]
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

  /// <summary>Joins elements with equal keys and tracks key changes in the inner source.</summary>
  /// <typeparam name="TOuter">The type of the outer elements.</typeparam>
  /// <typeparam name="TInner">The type of the inner elements.</typeparam>
  /// <typeparam name="TKey">The type of the join keys.</typeparam>
  /// <typeparam name="TResult">The type of the projected results.</typeparam>
  /// <param name="outer">The outer source to observe.</param>
  /// <param name="inner">The inner source to observe.</param>
  /// <param name="outerKeySelector">Maps the pair's lifetime and the outer element to a key.</param>
  /// <param name="innerKeySelector">Maps the pair's lifetime and the inner element to a source of keys.</param>
  /// <param name="resultSelector">Creates a result from the match's lifetime, the outer element, and the inner element.</param>
  /// <param name="comparer">The key comparer, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result for each pair of current elements whose keys match.</returns>
  /// <remarks>Matching starts once both keys are available. Each key emission ends the previous match and creates a new result if the keys compare equal.</remarks>
  /// <exception cref="ArgumentNullException">Either source or any selector is <see langword="null"/>.</exception>
  [Pure]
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

  /// <summary>Joins elements with equal keys and tracks key changes in the inner source.</summary>
  /// <typeparam name="TOuter">The type of the outer elements.</typeparam>
  /// <typeparam name="TInner">The type of the inner elements.</typeparam>
  /// <typeparam name="TKey">The type of the join keys.</typeparam>
  /// <typeparam name="TResult">The type of the projected results.</typeparam>
  /// <param name="outer">The outer source to observe.</param>
  /// <param name="inner">The inner source to observe.</param>
  /// <param name="outerKeySelector">Maps the outer element to a key.</param>
  /// <param name="innerKeySelector">Maps the inner element to a source of keys.</param>
  /// <param name="resultSelector">Creates a result from the matching outer and inner elements.</param>
  /// <param name="comparer">The key comparer, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result for each pair of current elements whose keys match.</returns>
  /// <remarks>Matching starts once both keys are available. Each key emission ends the previous match and creates a new result if the keys compare equal.</remarks>
  /// <exception cref="ArgumentNullException">Either source or any selector is <see langword="null"/>.</exception>
  [Pure]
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

  /// <summary>Joins elements with equal keys and tracks key changes in both sources.</summary>
  /// <typeparam name="TOuter">The type of the outer elements.</typeparam>
  /// <typeparam name="TInner">The type of the inner elements.</typeparam>
  /// <typeparam name="TKey">The type of the join keys.</typeparam>
  /// <typeparam name="TResult">The type of the projected results.</typeparam>
  /// <param name="outer">The outer source to observe.</param>
  /// <param name="inner">The inner source to observe.</param>
  /// <param name="outerKeySelector">Maps the pair's lifetime and the outer element to a source of keys.</param>
  /// <param name="innerKeySelector">Maps the pair's lifetime and the inner element to a source of keys.</param>
  /// <param name="resultSelector">Creates a result from the match's lifetime, the outer element, and the inner element.</param>
  /// <param name="comparer">The key comparer, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result for each pair of current elements whose keys match.</returns>
  /// <remarks>Matching starts once both keys are available. Each key emission ends the previous match and creates a new result if the keys compare equal.</remarks>
  /// <exception cref="ArgumentNullException">Either source or any selector is <see langword="null"/>.</exception>
  [Pure]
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

  /// <summary>Joins elements with equal keys and tracks key changes in both sources.</summary>
  /// <typeparam name="TOuter">The type of the outer elements.</typeparam>
  /// <typeparam name="TInner">The type of the inner elements.</typeparam>
  /// <typeparam name="TKey">The type of the join keys.</typeparam>
  /// <typeparam name="TResult">The type of the projected results.</typeparam>
  /// <param name="outer">The outer source to observe.</param>
  /// <param name="inner">The inner source to observe.</param>
  /// <param name="outerKeySelector">Maps the outer element to a source of keys.</param>
  /// <param name="innerKeySelector">Maps the inner element to a source of keys.</param>
  /// <param name="resultSelector">Creates a result from the matching outer and inner elements.</param>
  /// <param name="comparer">The key comparer, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view with one result for each pair of current elements whose keys match.</returns>
  /// <remarks>Matching starts once both keys are available. Each key emission ends the previous match and creates a new result if the keys compare equal.</remarks>
  /// <exception cref="ArgumentNullException">Either source or any selector is <see langword="null"/>.</exception>
  [Pure]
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
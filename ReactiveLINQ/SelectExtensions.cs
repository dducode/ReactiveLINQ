using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class SelectExtensions {

  /// <summary>Transforms each value emitted by the source.</summary>
  /// <typeparam name="T1">The type of the input values.</typeparam>
  /// <typeparam name="T2">The type of the projected values.</typeparam>
  /// <param name="source">The event source to observe.</param>
  /// <param name="selector">A function that transforms each input value.</param>
  /// <returns>An event source that emits the result of each transformation.</returns>
  [Pure]
  public static ISource<T2> Select<T1, T2>(this ISource<T1> source, Func<T1, T2> selector) {
    return new SelectSource<T1, T2>(source, selector);
  }

  /// <summary>Projects each element of the source while preserving its lifetime.</summary>
  /// <typeparam name="T1">The type of the input values.</typeparam>
  /// <typeparam name="T2">The type of the projected values.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="selector">A function that receives the element's lifetime and value and returns the projected value.</param>
  /// <returns>A view with one result per input occurrence, including equal results.</returns>
  [Pure]
  public static IViewableSource<T2> Select<T1, T2>(this IViewableSource<T1> source, Func<Lifetime, T1, T2> selector) {
    return new SelectViewableSource<T1, T2>(source, selector);
  }

  /// <summary>Projects each element of the source while preserving its lifetime.</summary>
  /// <typeparam name="T1">The type of the input values.</typeparam>
  /// <typeparam name="T2">The type of the projected values.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="selector">A function that transforms each input value.</param>
  /// <returns>A view with one result per input occurrence, including equal results.</returns>
  [Pure]
  public static IViewableSource<T2> Select<T1, T2>(this IViewableSource<T1> source, Func<T1, T2> selector) {
    return source.Select((_, x) => selector(x));
  }

  /// <summary>Projects the current property value and each subsequent value.</summary>
  /// <typeparam name="T1">The type of the input values.</typeparam>
  /// <typeparam name="T2">The type of the projected values.</typeparam>
  /// <param name="property">The property to observe.</param>
  /// <param name="selector">A function that receives the element's lifetime and value and returns the projected value.</param>
  /// <returns>A view of the projected value that is empty while the property is unset.</returns>
  [Pure]
  public static IViewableSource<T2> Select<T1, T2>(this IReadonlyProperty<T1> property, Func<Lifetime, T1, T2> selector) {
    return property.AsViewable().Select(selector);
  }

  /// <summary>Projects the current property value and each subsequent value.</summary>
  /// <typeparam name="T1">The type of the input values.</typeparam>
  /// <typeparam name="T2">The type of the projected values.</typeparam>
  /// <param name="property">The property to observe.</param>
  /// <param name="selector">A function that transforms each input value.</param>
  /// <returns>A view of the projected value that is empty while the property is unset.</returns>
  [Pure]
  public static IViewableSource<T2> Select<T1, T2>(this IReadonlyProperty<T1> property, Func<T1, T2> selector) {
    return property.AsViewable().Select(selector);
  }

  /// <summary>Projects each element of the list while preserving its lifetime.</summary>
  /// <typeparam name="T1">The type of the input values.</typeparam>
  /// <typeparam name="T2">The type of the projected values.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="selector">A function that receives the element's lifetime and value and returns the projected value.</param>
  /// <returns>A view with one result per input occurrence, including equal results.</returns>
  [Pure]
  public static IViewableSource<T2> Select<T1, T2>(this IViewableList<T1> list, Func<Lifetime, T1, T2> selector) where T1 : notnull where T2 : notnull {
    return list.AsViewable().Select(selector);
  }

  /// <summary>Projects each element of the list while preserving its lifetime.</summary>
  /// <typeparam name="T1">The type of the input values.</typeparam>
  /// <typeparam name="T2">The type of the projected values.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="selector">A function that transforms each input value.</param>
  /// <returns>A view with one result per input occurrence, including equal results.</returns>
  [Pure]
  public static IViewableSource<T2> Select<T1, T2>(this IViewableList<T1> list, Func<T1, T2> selector) where T1 : notnull where T2 : notnull {
    return list.AsViewable().Select(selector);
  }

  /// <summary>Projects each element of the set while preserving its lifetime.</summary>
  /// <typeparam name="T1">The type of the input values.</typeparam>
  /// <typeparam name="T2">The type of the projected values.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="selector">A function that receives the element's lifetime and value and returns the projected value.</param>
  /// <returns>A view with one result per input occurrence, including equal results.</returns>
  [Pure]
  public static IViewableSource<T2> Select<T1, T2>(this IViewableSet<T1> set, Func<Lifetime, T1, T2> selector) where T2 : notnull where T1 : notnull {
    return set.AsViewable().Select(selector);
  }

  /// <summary>Projects each element of the set while preserving its lifetime.</summary>
  /// <typeparam name="T1">The type of the input values.</typeparam>
  /// <typeparam name="T2">The type of the projected values.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="selector">A function that transforms each input value.</param>
  /// <returns>A view with one result per input occurrence, including equal results.</returns>
  [Pure]
  public static IViewableSource<T2> Select<T1, T2>(this IViewableSet<T1> set, Func<T1, T2> selector) where T2 : notnull where T1 : notnull {
    return set.AsViewable().Select(selector);
  }

}
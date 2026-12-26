using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class SelectManyExtensions {

  /// <summary>Combines each source element with each element of its selected source.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="source">The outer source to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner source given the outer element's lifetime and value.</param>
  /// <param name="resultSelector">A function that receives the pair's lifetime, the outer value, and the inner value.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>Removing an outer element ends observation of its selected source.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSource<T1> source, Func<Lifetime, T1, IViewableSource<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) {
    return new SelectManyViewableSource<T1, T2, T3>(source, sourceSelector, resultSelector);
  }

  /// <summary>Combines each source element with each element of its selected source.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="source">The outer source to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner source for each outer element.</param>
  /// <param name="resultSelector">A function that combines the outer and inner values.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>Removing an outer element ends observation of its selected source.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSource<T1> source, Func<T1, IViewableSource<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) {
    return source.SelectMany((_, x) => sourceSelector(x), (_, x, y) => resultSelector(x, y));
  }

  /// <summary>Flattens the inner sources selected for the outer elements.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <param name="source">The outer source to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner source for each outer element.</param>
  /// <returns>A view of all elements in the currently selected sources.</returns>
  /// <remarks>Removing an outer element ends observation of its selected source.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableSource<T1> source, Func<T1, IViewableSource<T2>> sourceSelector) {
    return source.SelectMany(sourceSelector, (x, y) => y);
  }

  /// <summary>Combines each list element with each element of its selected list.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="list">The outer list to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner list given the outer element's lifetime and value.</param>
  /// <param name="resultSelector">A function that receives the pair's lifetime, the outer value, and the inner value.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>Removing an outer element ends observation of its selected list.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableList<T1> list, Func<Lifetime, T1, IViewableList<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector)
    where T1 : notnull
    where T2 : notnull
    where T3 : notnull {
    return list.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  /// <summary>Combines each list element with each element of its selected list.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="list">The outer list to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner list for each outer element.</param>
  /// <param name="resultSelector">A function that combines the outer and inner values.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>Removing an outer element ends observation of its selected list.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableList<T1> list, Func<T1, IViewableList<T2>> sourceSelector, Func<T1, T2, T3> resultSelector)
    where T1 : notnull
    where T2 : notnull
    where T3 : notnull {
    return list.AsViewable().SelectMany((_, x) => sourceSelector(x).AsViewable(), (_, x, y) => resultSelector(x, y));
  }

  /// <summary>Combines each set element with each element of its selected set.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="source">The outer set to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner set given the outer element's lifetime and value.</param>
  /// <param name="resultSelector">A function that receives the pair's lifetime, the outer value, and the inner value.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>Removing an outer element ends observation of its selected set.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSet<T1> source, Func<Lifetime, T1, IViewableSet<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector)
    where T1 : notnull
    where T2 : notnull
    where T3 : notnull {
    return source.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  /// <summary>Combines each set element with each element of its selected set.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="source">The outer set to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner set for each outer element.</param>
  /// <param name="resultSelector">A function that combines the outer and inner values.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>Removing an outer element ends observation of its selected set.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSet<T1> source, Func<T1, IViewableSet<T2>> sourceSelector, Func<T1, T2, T3> resultSelector)
    where T1 : notnull
    where T2 : notnull
    where T3 : notnull {
    return source.AsViewable().SelectMany((_, x) => sourceSelector(x).AsViewable(), (_, x, y) => resultSelector(x, y));
  }

  /// <summary>Observes the list selected for each list element.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <param name="source">The outer list to observe.</param>
  /// <param name="selector">A function that selects an inner list given the outer element's lifetime and value.</param>
  /// <returns>A view of all elements in the currently selected lists.</returns>
  /// <remarks>Removing an outer element ends observation of its selected list.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableList<T1> source, Func<Lifetime, T1, IViewableList<T2>> selector)
    where T1 : notnull
    where T2 : notnull {
    return source.SelectMany(selector, (_, _, y) => y);
  }

  /// <summary>Observes the list selected for each list element.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <param name="source">The outer list to observe.</param>
  /// <param name="selector">A function that selects an inner list for each outer element.</param>
  /// <returns>A view of all elements in the currently selected lists.</returns>
  /// <remarks>Removing an outer element ends observation of its selected list.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableList<T1> source, Func<T1, IViewableList<T2>> selector)
    where T1 : notnull
    where T2 : notnull {
    return source.SelectMany((_, x) => selector(x));
  }

  /// <summary>Observes the set selected for each set element.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <param name="source">The outer set to observe.</param>
  /// <param name="selector">A function that selects an inner set given the outer element's lifetime and value.</param>
  /// <returns>A view of all elements in the currently selected sets.</returns>
  /// <remarks>Removing an outer element ends observation of its selected set.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableSet<T1> source, Func<Lifetime, T1, IViewableSet<T2>> selector) where T1 : notnull where T2 : notnull {
    return source.SelectMany(selector, (_, _, y) => y);
  }

  /// <summary>Observes the set selected for each set element.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <param name="source">The outer set to observe.</param>
  /// <param name="selector">A function that selects an inner set for each outer element.</param>
  /// <returns>A view of all elements in the currently selected sets.</returns>
  /// <remarks>Removing an outer element ends observation of its selected set.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableSet<T1> source, Func<T1, IViewableSet<T2>> selector) where T1 : notnull where T2 : notnull {
    return source.SelectMany((_, x) => selector(x));
  }

  /// <summary>Combines each list element with the current value of its selected property.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the selected property value.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="list">The outer list to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner property given the outer element's lifetime and value.</param>
  /// <param name="resultSelector">A function that receives the pair's lifetime, the outer value, and the inner value.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>Removing an outer element ends observation of its selected property.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableList<T1> list, Func<Lifetime, T1, IReadonlyProperty<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) where T1 : notnull {
    return list.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  /// <summary>Combines each list element with the current value of its selected property.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the selected property value.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="list">The outer list to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner property for each outer element.</param>
  /// <param name="resultSelector">A function that combines the outer and inner values.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>Removing an outer element ends observation of its selected property.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableList<T1> list, Func<T1, IReadonlyProperty<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) where T1 : notnull {
    return list.AsViewable().SelectMany((_, x) => sourceSelector(x).AsViewable(), (_, x, y) => resultSelector(x, y));
  }

  /// <summary>Combines each set element with the current value of its selected property.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the selected property value.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="set">The outer set to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner property given the outer element's lifetime and value.</param>
  /// <param name="resultSelector">A function that receives the pair's lifetime, the outer value, and the inner value.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>Removing an outer element ends observation of its selected property.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSet<T1> set, Func<Lifetime, T1, IReadonlyProperty<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) where T1 : notnull {
    return set.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  /// <summary>Combines each set element with the current value of its selected property.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the selected property value.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="set">The outer set to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner property for each outer element.</param>
  /// <param name="resultSelector">A function that combines the outer and inner values.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>Removing an outer element ends observation of its selected property.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSet<T1> set, Func<T1, IReadonlyProperty<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) where T1 : notnull {
    return set.AsViewable().SelectMany((_, x) => sourceSelector(x).AsViewable(), (_, x, y) => resultSelector(x, y));
  }

  /// <summary>Observes the property selected for each list element.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the selected property value.</typeparam>
  /// <param name="list">The outer list to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner property given the outer element's lifetime and value.</param>
  /// <returns>A view of the current values of the selected properties. Unset properties contribute no value.</returns>
  /// <remarks>Removing an outer element ends observation of its selected property.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableList<T1> list, Func<Lifetime, T1, IReadonlyProperty<T2>> sourceSelector) where T1 : notnull {
    return list.SelectMany(sourceSelector, (_, _, y) => y);
  }

  /// <summary>Observes the property selected for each list element.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the selected property value.</typeparam>
  /// <param name="list">The outer list to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner property for each outer element.</param>
  /// <returns>A view of the current values of the selected properties. Unset properties contribute no value.</returns>
  /// <remarks>Removing an outer element ends observation of its selected property.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableList<T1> list, Func<T1, IReadonlyProperty<T2>> sourceSelector) where T1 : notnull {
    return list.SelectMany((_, x) => sourceSelector(x));
  }

  /// <summary>Observes the property selected for each set element.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the selected property value.</typeparam>
  /// <param name="set">The outer set to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner property given the outer element's lifetime and value.</param>
  /// <returns>A view of the current values of the selected properties. Unset properties contribute no value.</returns>
  /// <remarks>Removing an outer element ends observation of its selected property.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableSet<T1> set, Func<Lifetime, T1, IReadonlyProperty<T2>> sourceSelector) where T1 : notnull {
    return set.SelectMany(sourceSelector, (_, _, y) => y);
  }

  /// <summary>Observes the property selected for each set element.</summary>
  /// <typeparam name="T1">The type of the outer elements.</typeparam>
  /// <typeparam name="T2">The type of the selected property value.</typeparam>
  /// <param name="set">The outer set to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner property for each outer element.</param>
  /// <returns>A view of the current values of the selected properties. Unset properties contribute no value.</returns>
  /// <remarks>Removing an outer element ends observation of its selected property.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableSet<T1> set, Func<T1, IReadonlyProperty<T2>> sourceSelector) where T1 : notnull {
    return set.SelectMany((_, x) => sourceSelector(x));
  }

  /// <summary>Combines the current property value with each element of its selected list.</summary>
  /// <typeparam name="T1">The type of the outer property value.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="property">The outer property to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner list given the outer element's lifetime and value.</param>
  /// <param name="resultSelector">A function that receives the pair's lifetime, the outer value, and the inner value.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>When the outer value changes, the view switches to the newly selected list.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<Lifetime, T1, IViewableList<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) where T2 : notnull {
    return property.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  /// <summary>Combines the current property value with each element of its selected list.</summary>
  /// <typeparam name="T1">The type of the outer property value.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="property">The outer property to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner list for each outer element.</param>
  /// <param name="resultSelector">A function that combines the outer and inner values.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>When the outer value changes, the view switches to the newly selected list.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<T1, IViewableList<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) where T2 : notnull {
    return property.SelectMany((_, x) => sourceSelector(x), (_, x, y) => resultSelector(x, y));
  }

  /// <summary>Observes the list selected for the current property value.</summary>
  /// <typeparam name="T1">The type of the outer property value.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <param name="property">The outer property to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner list for each outer element.</param>
  /// <returns>A view of all elements in the currently selected list.</returns>
  /// <remarks>When the outer value changes, the view switches to the newly selected list.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IReadonlyProperty<T1> property, Func<T1, IViewableList<T2>> sourceSelector) where T2 : notnull {
    return property.SelectMany(sourceSelector, (x, y) => y);
  }

  /// <summary>Combines the current property value with each element of its selected set.</summary>
  /// <typeparam name="T1">The type of the outer property value.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="property">The outer property to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner set given the outer element's lifetime and value.</param>
  /// <param name="resultSelector">A function that receives the pair's lifetime, the outer value, and the inner value.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>When the outer value changes, the view switches to the newly selected set.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<Lifetime, T1, IViewableSet<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) where T2 : notnull {
    return property.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  /// <summary>Combines the current property value with each element of its selected set.</summary>
  /// <typeparam name="T1">The type of the outer property value.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="property">The outer property to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner set for each outer element.</param>
  /// <param name="resultSelector">A function that combines the outer and inner values.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>When the outer value changes, the view switches to the newly selected set.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<T1, IViewableSet<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) where T2 : notnull {
    return property.SelectMany((_, x) => sourceSelector(x), (_, x, y) => resultSelector(x, y));
  }

  /// <summary>Observes the set selected for the current property value.</summary>
  /// <typeparam name="T1">The type of the outer property value.</typeparam>
  /// <typeparam name="T2">The type of the inner elements.</typeparam>
  /// <param name="property">The outer property to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner set for each outer element.</param>
  /// <returns>A view of all elements in the currently selected set.</returns>
  /// <remarks>When the outer value changes, the view switches to the newly selected set.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IReadonlyProperty<T1> property, Func<T1, IViewableSet<T2>> sourceSelector) where T2 : notnull {
    return property.SelectMany(sourceSelector, (x, y) => y);
  }

  /// <summary>Combines the current values of the outer property and the inner property it selects.</summary>
  /// <typeparam name="T1">The type of the outer property value.</typeparam>
  /// <typeparam name="T2">The type of the selected property value.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="property">The outer property to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner property given the outer element's lifetime and value.</param>
  /// <param name="resultSelector">A function that receives the pair's lifetime, the outer value, and the inner value.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>When the outer value changes, the view switches to the newly selected property.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<Lifetime, T1, IReadonlyProperty<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) where T2 : notnull {
    return property.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  /// <summary>Combines the current values of the outer property and the inner property it selects.</summary>
  /// <typeparam name="T1">The type of the outer property value.</typeparam>
  /// <typeparam name="T2">The type of the selected property value.</typeparam>
  /// <typeparam name="T3">The type of the projected results.</typeparam>
  /// <param name="property">The outer property to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner property for each outer element.</param>
  /// <param name="resultSelector">A function that combines the outer and inner values.</param>
  /// <returns>A view with one result for each pair while both values are present.</returns>
  /// <remarks>When the outer value changes, the view switches to the newly selected property.</remarks>
  [Pure]
  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<T1, IReadonlyProperty<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) where T2 : notnull {
    return property.SelectMany((_, x) => sourceSelector(x), (_, x, y) => resultSelector(x, y));
  }

  /// <summary>Tracks the value of the inner property selected by the outer property.</summary>
  /// <typeparam name="T1">The type of the outer property value.</typeparam>
  /// <typeparam name="T2">The type of the selected property value.</typeparam>
  /// <param name="property">The outer property to observe.</param>
  /// <param name="sourceSelector">A function that selects an inner property for each outer element.</param>
  /// <returns>A view of the current values of the selected properties. Unset properties contribute no value.</returns>
  /// <remarks>When the outer value changes, the view switches to the newly selected property.</remarks>
  [Pure]
  public static IViewableSource<T2> SelectMany<T1, T2>(this IReadonlyProperty<T1> property, Func<T1, IReadonlyProperty<T2>> sourceSelector) where T2 : notnull {
    return property.SelectMany(sourceSelector, (x, y) => y);
  }

  /// <summary>Flattens the current inner sources into a single view.</summary>
  /// <typeparam name="T">The type of the inner elements.</typeparam>
  /// <param name="source">The source of inner sources to observe.</param>
  /// <returns>A view of all current inner elements. Removing an inner source removes its contributions.</returns>
  [Pure]
  public static IViewableSource<T> SelectMany<T>(this IViewableSource<IViewableSource<T>> source) where T : notnull {
    return source.SelectMany((_, s) => s, (_, _, y) => y);
  }

}
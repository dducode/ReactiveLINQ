using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class WhereExtensions {

  /// <summary>Filters the values emitted by the source.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="source">The event source to observe.</param>
  /// <param name="predicate">A function that tests each emitted value.</param>
  /// <returns>An event source that forwards only values that pass the test.</returns>
  [Pure]
  public static ISource<T> Where<T>(this ISource<T> source, Func<T, bool> predicate) {
    return new WhereSource<T>(source, predicate);
  }

  /// <summary>Filters elements of the source using a predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A view that preserves the lifetimes of the elements that pass the test.</returns>
  [Pure]
  public static IViewableSource<T> Where<T>(this IViewableSource<T> source, Func<T, bool> predicate) where T : notnull {
    return new WhereViewableSource<T>(source, predicate);
  }

  /// <summary>Filters the current property value using a predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="property">The property to observe.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A view that preserves the lifetimes of the elements that pass the test.</returns>
  [Pure]
  public static IViewableSource<T> Where<T>(this IReadonlyProperty<T> property, Func<T, bool> predicate) where T : notnull {
    return property.AsViewable().Where(predicate);
  }

  /// <summary>Filters elements of the list using a predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A view that preserves the lifetimes of the elements that pass the test.</returns>
  [Pure]
  public static IViewableSource<T> Where<T>(this IViewableList<T> list, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().Where(predicate);
  }

  /// <summary>Filters elements of the set using a predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A view that preserves the lifetimes of the elements that pass the test.</returns>
  [Pure]
  public static IViewableSource<T> Where<T>(this IViewableSet<T> set, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().Where(predicate);
  }

  /// <summary>Filters elements of the source using the latest result of a reactive predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="predicate">A function that maps an element's lifetime and value to a source of Boolean test results.</param>
  /// <returns>A view that includes an element only while its latest test result is <see langword="true"/>.</returns>
  /// <remarks>Each transition to <see langword="true"/> starts a new lifetime in the filtered view. Elements awaiting their first result are excluded.</remarks>
  [Pure]
  public static IViewableSource<T> Where<T>(this IViewableSource<T> source, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return new WhereViewableSourceFlat<T>(source, predicate);
  }

  /// <summary>Filters elements of the source using the latest result of a reactive predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A view that includes an element only while its latest test result is <see langword="true"/>.</returns>
  /// <remarks>Each transition to <see langword="true"/> starts a new lifetime in the filtered view. Elements awaiting their first result are excluded.</remarks>
  [Pure]
  public static IViewableSource<T> Where<T>(this IViewableSource<T> source, Func<T, ISource<bool>> predicate) where T : notnull {
    return new WhereViewableSourceFlat<T>(source, (_, x) => predicate(x));
  }

  /// <summary>Filters the current property value using the latest result of a reactive predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="property">The property to observe.</param>
  /// <param name="predicate">A function that maps an element's lifetime and value to a source of Boolean test results.</param>
  /// <returns>A view that includes an element only while its latest test result is <see langword="true"/>.</returns>
  /// <remarks>Each transition to <see langword="true"/> starts a new lifetime in the filtered view. Elements awaiting their first result are excluded.</remarks>
  [Pure]
  public static IViewableSource<T> Where<T>(this IReadonlyProperty<T> property, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return property.AsViewable().Where(predicate);
  }

  /// <summary>Filters the current property value using the latest result of a reactive predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="property">The property to observe.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A view that includes an element only while its latest test result is <see langword="true"/>.</returns>
  /// <remarks>Each transition to <see langword="true"/> starts a new lifetime in the filtered view. Elements awaiting their first result are excluded.</remarks>
  [Pure]
  public static IViewableSource<T> Where<T>(this IReadonlyProperty<T> property, Func<T, ISource<bool>> predicate) where T : notnull {
    return property.AsViewable().Where(predicate);
  }

  /// <summary>Filters elements of the list using the latest result of a reactive predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="predicate">A function that maps an element's lifetime and value to a source of Boolean test results.</param>
  /// <returns>A view that includes an element only while its latest test result is <see langword="true"/>.</returns>
  /// <remarks>Each transition to <see langword="true"/> starts a new lifetime in the filtered view. Elements awaiting their first result are excluded.</remarks>
  [Pure]
  public static IViewableSource<T> Where<T>(this IViewableList<T> list, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Where(predicate);
  }

  /// <summary>Filters elements of the list using the latest result of a reactive predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A view that includes an element only while its latest test result is <see langword="true"/>.</returns>
  /// <remarks>Each transition to <see langword="true"/> starts a new lifetime in the filtered view. Elements awaiting their first result are excluded.</remarks>
  [Pure]
  public static IViewableSource<T> Where<T>(this IViewableList<T> list, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Where(predicate);
  }

  /// <summary>Filters elements of the set using the latest result of a reactive predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="predicate">A function that maps an element's lifetime and value to a source of Boolean test results.</param>
  /// <returns>A view that includes an element only while its latest test result is <see langword="true"/>.</returns>
  /// <remarks>Each transition to <see langword="true"/> starts a new lifetime in the filtered view. Elements awaiting their first result are excluded.</remarks>
  [Pure]
  public static IViewableSource<T> Where<T>(this IViewableSet<T> set, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Where(predicate);
  }

  /// <summary>Filters elements of the set using the latest result of a reactive predicate.</summary>
  /// <typeparam name="T">The type of the input values.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A view that includes an element only while its latest test result is <see langword="true"/>.</returns>
  /// <remarks>Each transition to <see langword="true"/> starts a new lifetime in the filtered view. Elements awaiting their first result are excluded.</remarks>
  [Pure]
  public static IViewableSource<T> Where<T>(this IViewableSet<T> set, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Where(predicate);
  }

}
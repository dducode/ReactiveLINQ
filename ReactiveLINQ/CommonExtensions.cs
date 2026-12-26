using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive;

public static class CommonExtensions {

  /// <summary>Exposes the source as <see cref="ISource{T}"/>.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The event source to return.</param>
  /// <returns>The same source instance.</returns>
  [Pure]
  public static ISource<T> AsSource<T>(this ISource<T> source) {
    return source;
  }

  /// <summary>Creates a reactive view of the distinct elements in the source.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>For each distinct value, the view retains the first observed element until the last equal occurrence is removed.</returns>
  [Pure]
  public static IViewableSource<T> Distinct<T>(this IViewableSource<T> source, IEqualityComparer<T>? comparer = null) where T : notnull {
    return new DistinctSource<T>(source, comparer ?? EqualityComparer<T>.Default);
  }

  /// <summary>Creates a reactive view of the distinct elements in the list.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>For each distinct value, the view retains the first observed element until the last equal occurrence is removed.</returns>
  [Pure]
  public static IViewableSource<T> Distinct<T>(this IViewableList<T> list, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().Distinct(comparer);
  }

  /// <summary>Creates a reactive view of the distinct elements present in both inputs.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The first source to observe.</param>
  /// <param name="other">The second source to observe.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A viewable source that emits matching elements from the first input.</returns>
  [Pure]
  public static IViewableSource<T> Intersect<T>(this IViewableSource<T> source, IViewableSource<T> other, IEqualityComparer<T>? comparer = null) where T : notnull {
    comparer ??= EqualityComparer<T>.Default;
    return source.Distinct(comparer)
      .Cross(other.Distinct(comparer))
      .Where(pair => comparer.Equals(pair.Item1, pair.Item2))
      .Select(pair => pair.Item1);
  }

  /// <summary>Creates a reactive view of the distinct elements present in both inputs.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The first list to observe.</param>
  /// <param name="other">The second list to observe.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A viewable source that emits matching elements from the first input.</returns>
  [Pure]
  public static IViewableSource<T> Intersect<T>(this IViewableList<T> list, IViewableList<T> other, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().Intersect(other.AsViewable(), comparer);
  }

  /// <summary>Creates a reactive view of the distinct elements present in both inputs.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The first set to observe.</param>
  /// <param name="other">The second set to observe.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A viewable source that emits matching elements from the first input.</returns>
  [Pure]
  public static IViewableSource<T> Intersect<T>(this IViewableSet<T> set, IViewableSet<T> other, IEqualityComparer<T>? comparer = null) where T : notnull {
    return set.AsViewable().Intersect(other.AsViewable(), comparer);
  }

  /// <summary>Creates a reactive view of the distinct elements present in either input.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The first source to observe.</param>
  /// <param name="other">The second source to observe.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view that retains one element per distinct value as long as it occurs in either input.</returns>
  [Pure]
  public static IViewableSource<T> Union<T>(this IViewableSource<T> source, IViewableSource<T> other, IEqualityComparer<T>? comparer = null) where T : notnull {
    return source.Concat(other).Distinct(comparer);
  }

  /// <summary>Creates a reactive view of the distinct elements present in either input.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The first list to observe.</param>
  /// <param name="other">The second list to observe.</param>
  /// <param name="comparer">The equality comparer to use, or <see langword="null"/> to use the default comparer.</param>
  /// <returns>A view that retains one element per distinct value as long as it occurs in either input.</returns>
  [Pure]
  public static IViewableSource<T> Union<T>(this IViewableList<T> list, IViewableList<T> other, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.Concat(other).Distinct(comparer);
  }

  /// <summary>Combines the elements of two sets into a single reactive view.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The first set to observe.</param>
  /// <param name="other">The second set to observe.</param>
  /// <returns>A viewable source that emits elements from both sets, including duplicates when an element belongs to both.</returns>
  [Pure]
  public static IViewableSource<T> Union<T>(this IViewableSet<T> set, IViewableSet<T> other) where T : notnull {
    return set.Concat(other);
  }

  /// <summary>Tracks the earliest observed element still present in the source.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the first element or the default value of <typeparamref name="T"/> when the source is empty.</returns>
  [Pure]
  public static IReadonlyProperty<T?> FirstOrDefault<T>(this IViewableSource<T> source, Lifetime lifetime) where T : notnull {
    var dest = new ViewableProperty<T?>(default);
    IReadonlyViewableList<T> list = source.ToViewableList(lifetime);

    list.Advise(lifetime, listEvent => {
      switch (listEvent.Kind) {
        case AddUpdateRemove.Add:
        case AddUpdateRemove.Update:
          if (listEvent.Index == 0)
            dest.Value = listEvent.NewValue;
          break;
        case AddUpdateRemove.Remove:
          if (listEvent.Index == 0)
            dest.Value = list.Count > 0 ? list[0] : default;
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    });

    return dest;
  }

  /// <summary>Tracks the most recently observed element still present in the source.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the last element or the default value of <typeparamref name="T"/> when the source is empty.</returns>
  [Pure]
  public static IReadonlyProperty<T?> LastOrDefault<T>(this IViewableSource<T> source, Lifetime lifetime) where T : notnull {
    var dest = new ViewableProperty<T?>(default);
    IReadonlyViewableList<T> list = source.ToViewableList(lifetime);

    list.Advise(lifetime, listEvent => {
      switch (listEvent.Kind) {
        case AddUpdateRemove.Add:
        case AddUpdateRemove.Update:
          if (listEvent.Index == list.Count - 1)
            dest.Value = listEvent.NewValue;
          break;
        case AddUpdateRemove.Remove:
          if (listEvent.Index == list.Count)
            dest.Value = list.Count > 0 ? list[list.Count - 1] : default;
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    });

    return dest;
  }

}
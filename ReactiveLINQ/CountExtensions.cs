using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

/// <summary>Provides observable counts and numeric aggregates.</summary>
public static class CountExtensions {

  /// <summary>Tracks the number of elements in the source.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the current count.</returns>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSource<T> source, Lifetime lifetime) where T : notnull {
    var dest = new ViewableProperty<int>(0);
    source.View(lifetime, (lx, _) => {
      dest.Value++;
      lx.OnTermination(() => dest.Value--);
    });
    return dest;
  }

  /// <summary>Tracks the number of matching elements in the source.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property counting current elements that satisfy the predicate.</returns>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return source.Where(predicate).Count(lifetime);
  }

  /// <summary>Tracks the number of elements passing their latest predicate test in the source.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps an element's lifetime and value to a source of Boolean test results.</param>
  /// <returns>A read-only property counting current elements whose latest test result is <see langword="true"/>.</returns>
  /// <remarks>An element contributes to the count only after its predicate has emitted a result.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSource<T> source, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return source.Where(predicate).Count(lifetime);
  }

  /// <summary>Tracks the number of elements passing their latest predicate test in the source.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property counting current elements whose latest test result is <see langword="true"/>.</returns>
  /// <remarks>An element contributes to the count only after its predicate has emitted a result.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return source.Where(predicate).Count(lifetime);
  }

  /// <summary>Tracks the number of elements in the list.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the current count.</returns>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<T> list, Lifetime lifetime) where T : notnull {
    var dest = new ViewableProperty<int>(0);

    list.Advise(lifetime, listEvent => {
      switch (listEvent.Kind) {
        case AddUpdateRemove.Add:
          dest.Value++;
          break;
        case AddUpdateRemove.Update:
          break;
        case AddUpdateRemove.Remove:
          dest.Value--;
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    });

    return dest;
  }

  /// <summary>Tracks the number of elements in the set.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the current count.</returns>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<T> set, Lifetime lifetime) where T : notnull {
    return set.AsViewable().Count(lifetime);
  }

  /// <summary>Tracks the number of matching elements in the list.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property counting current elements that satisfy the predicate.</returns>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().Count(lifetime, predicate);
  }

  /// <summary>Tracks the number of elements passing their latest predicate test in the list.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps an element's lifetime and value to a source of Boolean test results.</param>
  /// <returns>A read-only property counting current elements whose latest test result is <see langword="true"/>.</returns>
  /// <remarks>An element contributes to the count only after its predicate has emitted a result.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<T> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Count(lifetime, predicate);
  }

  /// <summary>Tracks the number of elements passing their latest predicate test in the list.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property counting current elements whose latest test result is <see langword="true"/>.</returns>
  /// <remarks>An element contributes to the count only after its predicate has emitted a result.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Count(lifetime, predicate);
  }

  /// <summary>Tracks the number of matching elements in the set.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property counting current elements that satisfy the predicate.</returns>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().Count(lifetime, predicate);
  }

  /// <summary>Tracks the number of elements passing their latest predicate test in the set.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps an element's lifetime and value to a source of Boolean test results.</param>
  /// <returns>A read-only property counting current elements whose latest test result is <see langword="true"/>.</returns>
  /// <remarks>An element contributes to the count only after its predicate has emitted a result.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<T> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Count(lifetime, predicate);
  }

  /// <summary>Tracks the number of elements passing their latest predicate test in the set.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="set">The set to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property counting current elements whose latest test result is <see langword="true"/>.</returns>
  /// <remarks>An element contributes to the count only after its predicate has emitted a result.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Count(lifetime, predicate);
  }

  /// <summary>Tracks the number of elements across all nested sources.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the current count.</returns>
  /// <remarks>Each occurrence counts separately, including equal values from different sources.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime) where T : notnull {
    return list.AsViewable().SelectMany().Count(lifetime);
  }

  /// <summary>Tracks the number of elements across all nested sources.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the current count.</returns>
  /// <remarks>Each occurrence counts separately, including equal values from different sources.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime) where T : notnull {
    return set.AsViewable().SelectMany().Count(lifetime);
  }

  /// <summary>Tracks the number of matching elements across all nested sources.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property counting current elements that satisfy the predicate.</returns>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  /// <summary>Tracks the number of elements passing their latest predicate test across all nested sources.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps an element's lifetime and value to a source of Boolean test results.</param>
  /// <returns>A read-only property counting current elements whose latest test result is <see langword="true"/>.</returns>
  /// <remarks>An element contributes to the count only after its predicate has emitted a result.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  /// <summary>Tracks the number of elements passing their latest predicate test across all nested sources.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property counting current elements whose latest test result is <see langword="true"/>.</returns>
  /// <remarks>An element contributes to the count only after its predicate has emitted a result.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  /// <summary>Tracks the number of matching elements across all nested sources.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function evaluated once when each element enters the view.</param>
  /// <returns>A read-only property counting current elements that satisfy the predicate.</returns>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  /// <summary>Tracks the number of elements passing their latest predicate test across all nested sources.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that maps an element's lifetime and value to a source of Boolean test results.</param>
  /// <returns>A read-only property counting current elements whose latest test result is <see langword="true"/>.</returns>
  /// <remarks>An element contributes to the count only after its predicate has emitted a result.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  /// <summary>Tracks the number of elements passing their latest predicate test across all nested sources.</summary>
  /// <typeparam name="T">The type of the elements in each nested source.</typeparam>
  /// <param name="set">The set of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="predicate">A function that returns a source of Boolean test results for each element.</param>
  /// <returns>A read-only property counting current elements whose latest test result is <see langword="true"/>.</returns>
  /// <remarks>An element contributes to the count only after its predicate has emitted a result.</remarks>
  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  /// <summary>Tracks the sum of the values in the source.</summary>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the running total, initially zero for an empty input.</returns>
  [Pure]
  public static IReadonlyProperty<float> Sum(this IViewableSource<float> source, Lifetime lifetime) {
    var dest = new ViewableProperty<float>(0);
    source.View(lifetime, (lx, value) => {
      dest.Value += value;
      lx.OnTermination(() => dest.Value -= value);
    });
    return dest;
  }

  /// <summary>Tracks the sum of the values in the list.</summary>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the running total, initially zero for an empty input.</returns>
  public static IReadonlyProperty<float> Sum(this IViewableList<float> list, Lifetime lifetime) {
    var dest = new ViewableProperty<float>(0);

    list.Advise(lifetime, listEvent => {
      switch (listEvent.Kind) {
        case AddUpdateRemove.Add:
          dest.Value += listEvent.NewValue;
          break;
        case AddUpdateRemove.Update:
          dest.Value += listEvent.NewValue - listEvent.OldValue;
          break;
        case AddUpdateRemove.Remove:
          dest.Value -= listEvent.OldValue;
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    });

    return dest;
  }

  /// <summary>Tracks the sum of the values across all nested sources.</summary>
  /// <param name="list">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the running total, initially zero for an empty input.</returns>
  [Pure]
  public static IReadonlyProperty<float> Sum(this IViewableList<IViewableSource<float>> list, Lifetime lifetime) {
    return list.AsViewable().SelectMany().Sum(lifetime);
  }

  /// <summary>Tracks the arithmetic mean of the values in the list.</summary>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the mean, or <see langword="null"/> when there are no values.</returns>
  [Pure]
  public static IReadonlyProperty<float?> Average(this IViewableList<float> list, Lifetime lifetime) {
    return list.Count(lifetime).Compose(lifetime, list.Sum(lifetime), (count, sum) => (float?)(count > 0 ? sum / count : null));
  }

  /// <summary>Tracks the arithmetic mean of the values across all nested sources.</summary>
  /// <param name="source">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the mean, or <see langword="null"/> when there are no values.</returns>
  /// <remarks>Each element contributes equally, regardless of the size of its source.</remarks>
  [Pure]
  public static IReadonlyProperty<float?> Average(this IViewableList<IViewableSource<float>> source, Lifetime lifetime) {
    return source.Count(lifetime).Compose(lifetime, source.Sum(lifetime), (count, sum) => (float?)(count > 0 ? sum / count : null));
  }

  /// <summary>Tracks the largest value in the source.</summary>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the current maximum.</returns>
  /// <remarks>The property is unset until the first value arrives. Removing the last value sets it to <see langword="null"/>.</remarks>
  public static IReadonlyProperty<float?> Max(this IViewableSource<float> source, Lifetime lifetime) {
    var list = new ViewableList<float>();

    source.ToViewableList(lifetime).Advise(lifetime, listEvent => {
      switch (listEvent.Kind) {
        case AddUpdateRemove.Add:
          list.Insert(listEvent.Index, listEvent.NewValue);
          break;
        case AddUpdateRemove.Update:
          list[listEvent.Index] = listEvent.NewValue;
          break;
        case AddUpdateRemove.Remove:
          list.RemoveAt(listEvent.Index);
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    });

    return list.Max(lifetime);
  }

  /// <summary>Tracks the largest value in the list.</summary>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the current maximum.</returns>
  /// <remarks>The property is unset until the first value arrives. Removing the last value sets it to <see langword="null"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<float?> Max(this IViewableList<float> list, Lifetime lifetime) {
    var dest = new ViewableProperty<float?>();
    var sortedList = new List<float>();

    list.Advise(lifetime, listEvent => {
      switch (listEvent.Kind) {
        case AddUpdateRemove.Add:
          sortedList.Add(listEvent.NewValue);
          break;
        case AddUpdateRemove.Update:
          int i = sortedList.IndexOf(listEvent.OldValue);
          sortedList[i] = listEvent.NewValue;
          break;
        case AddUpdateRemove.Remove:
          sortedList.RemoveAt(sortedList.IndexOf(listEvent.OldValue));
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }

      sortedList.Sort();
      if (sortedList.Count > 0)
        dest.Value = sortedList[^1];
      else
        dest.Value = null;
    });

    return dest;
  }

  /// <summary>Tracks the largest value across all nested sources.</summary>
  /// <param name="source">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the current maximum.</returns>
  /// <remarks>The property is unset until the first value arrives. Removing the last value sets it to <see langword="null"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<float?> Max(this IViewableList<IViewableSource<float>> source, Lifetime lifetime) {
    return source.AsViewable().SelectMany().Max(lifetime);
  }

  /// <summary>Tracks the smallest value in the source.</summary>
  /// <param name="source">The source to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the current minimum.</returns>
  /// <remarks>The property is unset until the first value arrives. Removing the last value sets it to <see langword="null"/>.</remarks>
  public static IReadonlyProperty<float?> Min(this IViewableSource<float> source, Lifetime lifetime) {
    var list = new ViewableList<float>();

    source.ToViewableList(lifetime).Advise(lifetime, listEvent => {
      switch (listEvent.Kind) {
        case AddUpdateRemove.Add:
          list.Insert(listEvent.Index, listEvent.NewValue);
          break;
        case AddUpdateRemove.Update:
          list[listEvent.Index] = listEvent.NewValue;
          break;
        case AddUpdateRemove.Remove:
          list.RemoveAt(listEvent.Index);
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    });

    return list.Min(lifetime);
  }

  /// <summary>Tracks the smallest value in the list.</summary>
  /// <param name="source">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the current minimum.</returns>
  /// <remarks>The property is unset until the first value arrives. Removing the last value sets it to <see langword="null"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<float?> Min(this IViewableList<float> source, Lifetime lifetime) {
    var dest = new ViewableProperty<float?>();
    var sortedList = new List<float>();

    source.Advise(lifetime, listEvent => {
      switch (listEvent.Kind) {
        case AddUpdateRemove.Add:
          sortedList.Add(listEvent.NewValue);
          break;
        case AddUpdateRemove.Update:
          int i = sortedList.IndexOf(listEvent.OldValue);
          sortedList[i] = listEvent.NewValue;
          break;
        case AddUpdateRemove.Remove:
          sortedList.RemoveAt(sortedList.IndexOf(listEvent.OldValue));
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }

      sortedList.Sort();
      if (sortedList.Count > 0)
        dest.Value = sortedList[0];
      else
        dest.Value = null;
    });

    return dest;
  }

  /// <summary>Tracks the smallest value across all nested sources.</summary>
  /// <param name="source">The list of sources to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <returns>A read-only property containing the current minimum.</returns>
  /// <remarks>The property is unset until the first value arrives. Removing the last value sets it to <see langword="null"/>.</remarks>
  [Pure]
  public static IReadonlyProperty<float?> Min(this IViewableList<IViewableSource<float>> source, Lifetime lifetime) {
    return source.AsViewable().SelectMany().Min(lifetime);
  }

}
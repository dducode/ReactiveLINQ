using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class CountExtensions {

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSource<T> source, Lifetime lifetime) where T : notnull {
    var dest = new ViewableProperty<int>(0);
    source.View(lifetime, (lx, _) => {
      dest.Value++;
      lx.OnTermination(() => dest.Value--);
    });
    return dest;
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return source.Where(predicate).Count(lifetime);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSource<T> source, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return source.Where(predicate).Count(lifetime);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return source.Where(predicate).Count(lifetime);
  }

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

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<T> set, Lifetime lifetime) where T : notnull {
    return set.AsViewable().Count(lifetime);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<T> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<T> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime) where T : notnull {
    return list.AsViewable().SelectMany().Count(lifetime);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime) where T : notnull {
    return set.AsViewable().SelectMany().Count(lifetime);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<int> Count<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Count(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<float> Sum(this IViewableSource<float> source, Lifetime lifetime) {
    var dest = new ViewableProperty<float>(0);
    source.View(lifetime, (lx, value) => {
      dest.Value += value;
      lx.OnTermination(() => dest.Value -= value);
    });
    return dest;
  }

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

  [Pure]
  public static IReadonlyProperty<float> Sum(this IViewableList<IViewableSource<float>> list, Lifetime lifetime) {
    return list.AsViewable().SelectMany().Sum(lifetime);
  }

  [Pure]
  public static IReadonlyProperty<float?> Average(this IViewableList<float> list, Lifetime lifetime) {
    return list.Count(lifetime).Compose(lifetime, list.Sum(lifetime), (count, sum) => (float?)(count > 0 ? sum / count : null));
  }

  [Pure]
  public static IReadonlyProperty<float?> Average(this IViewableList<IViewableSource<float>> source, Lifetime lifetime) {
    return source.Count(lifetime).Compose(lifetime, source.Sum(lifetime), (count, sum) => (float?)(count > 0 ? sum / count : null));
  }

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

  [Pure]
  public static IReadonlyProperty<float?> Max(this IViewableList<IViewableSource<float>> source, Lifetime lifetime) {
    return source.AsViewable().SelectMany().Max(lifetime);
  }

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

  [Pure]
  public static IReadonlyProperty<float?> Min(this IViewableList<IViewableSource<float>> source, Lifetime lifetime) {
    return source.AsViewable().SelectMany().Min(lifetime);
  }

}
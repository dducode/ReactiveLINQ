using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive;

public static class CommonExtensions {

  public static ISource<T> AsSource<T>(this ISource<T> source) {
    return source;
  }

  public static IViewableSource<T> Distinct<T>(this IViewableSource<T> source, IEqualityComparer<T>? comparer = null) where T : notnull {
    return new DistinctSource<T>(source, comparer ?? EqualityComparer<T>.Default);
  }

  public static IViewableSource<T> Distinct<T>(this IViewableList<T> list, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().Distinct(comparer);
  }

  public static IViewableSource<T> Intersect<T>(this IViewableSource<T> source, IViewableSource<T> other, IEqualityComparer<T>? comparer = null) where T : notnull {
    comparer ??= EqualityComparer<T>.Default;
    return source.Distinct(comparer)
      .Cross(other.Distinct(comparer))
      .Where(pair => comparer.Equals(pair.Item1, pair.Item2))
      .Select(pair => pair.Item1);
  }

  public static IViewableSource<T> Intersect<T>(this IViewableList<T> list, IViewableList<T> other, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().Intersect(other.AsViewable(), comparer);
  }

  public static IViewableSource<T> Intersect<T>(this IViewableSet<T> set, IViewableSet<T> other, IEqualityComparer<T>? comparer = null) where T : notnull {
    return set.AsViewable().Intersect(other.AsViewable(), comparer);
  }

  public static IViewableSource<T> Union<T>(this IViewableSource<T> source, IViewableSource<T> other, IEqualityComparer<T>? comparer = null) where T : notnull {
    return source.Concat(other).Distinct(comparer);
  }

  public static IViewableSource<T> Union<T>(this IViewableList<T> list, IViewableList<T> other, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.Concat(other).Distinct(comparer);
  }

  public static IViewableSource<T> Union<T>(this IViewableSet<T> list, IViewableSet<T> other) where T : notnull {
    return list.Concat(other);
  }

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
            dest.Value = list.Count > 0 ? list[^1] : default;
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    });

    return dest;
  }

}
using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

public static class ConcatExtensions {

  public static ISource<T> Concat<T>(this ISource<T> source, ISource<T> other) {
    return new ConcatSource<T>(source, other);
  }

  public static IViewableSource<T> Concat<T>(this IViewableSource<T> source, IViewableSource<T> other) {
    return new ConcatViewableSource<T>(source, other);
  }

  public static IViewableSource<T> Concat<T>(this IViewableList<T> list, IViewableList<T> other) where T : notnull {
    return list.AsViewable().Concat(other.AsViewable());
  }

  public static IViewableSource<T> Concat<T>(this IViewableSet<T> set, IViewableSet<T> other) where T : notnull {
    return set.AsViewable().Concat(other.AsViewable());
  }

}
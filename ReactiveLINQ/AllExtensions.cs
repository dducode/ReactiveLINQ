using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class AllExtensions {

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return source.Count(lifetime, x => !predicate(x)).Select(count => count == 0).ToViewableProperty(lifetime);
  }

  [Pure]
  public static IReadonlyProperty<bool> All(this IViewableSource<bool> source, Lifetime lifetime) {
    return source.All(lifetime, value => value);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSource<T> source, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return source.Count(lifetime, (lx, x) => predicate(lx, x).Not()).Select(count => count == 0).ToViewableProperty(lifetime);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return source.All(lifetime, (_, x) => predicate(x));
  }

  [Pure]
  public static IReadonlyProperty<bool> All(this IViewableSource<ISource<bool>> source, Lifetime lifetime) {
    return source.All(lifetime, value => value);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().All(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<T> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().All(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().All(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().All(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<T> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().All(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().All(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().SelectMany().All(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().All(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().All(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().SelectMany().All(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().All(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> All<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().All(lifetime, predicate);
  }

}
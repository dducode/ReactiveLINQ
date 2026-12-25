using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class AnyExtensions {

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return source.Count(lifetime, predicate).Select(count => count > 0).ToViewableProperty(lifetime);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSource<T> source, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return source.Count(lifetime, predicate).Select(count => count > 0).ToViewableProperty(lifetime);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSource<T> source, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return source.Any(lifetime, (_, x) => predicate(x));
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<T> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<T> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<T> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<T> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().SelectMany().Any(lifetime, predicate);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<T> list, Lifetime lifetime) where T : notnull {
    return list.Any(lifetime, _ => true);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<T> set, Lifetime lifetime) where T : notnull {
    return set.Any(lifetime, _ => true);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime) where T : notnull {
    return list.Any(lifetime, (T _) => true);
  }

  [Pure]
  public static IReadonlyProperty<bool> Any<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime) where T : notnull {
    return set.Any(lifetime, (T _) => true);
  }

}
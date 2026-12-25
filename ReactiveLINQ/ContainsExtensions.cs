using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class ContainsExtensions {

  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSource<T> source, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    comparer ??= EqualityComparer<T>.Default;
    return source.Any(lifetime, x => comparer.Equals(x, element));
  }

  [Pure]
  public static IReadonlyProperty<bool> Equals<T>(this IReadonlyProperty<T> property, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return property.AsViewable().Contains(lifetime, element, comparer);
  }

  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableList<T> list, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().Contains(lifetime, element, comparer);
  }

  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSet<T> set, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return set.AsViewable().Contains(lifetime, element, comparer);
  }

  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().SelectMany().Contains(lifetime, element, comparer);
  }

  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, T element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return set.AsViewable().SelectMany().Contains(lifetime, element, comparer);
  }

  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSource<T> source, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    comparer ??= EqualityComparer<T>.Default;
    return source.Any(lifetime, x => element.Select(y => comparer.Equals(x, y)));
  }

  [Pure]
  public static IReadonlyProperty<bool> Equals<T>(this IReadonlyProperty<T> property, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return property.AsViewable().Contains(lifetime, element, comparer);
  }

  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableList<T> list, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().Contains(lifetime, element, comparer);
  }

  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSet<T> set, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return set.AsViewable().Contains(lifetime, element, comparer);
  }

  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableList<IViewableSource<T>> list, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return list.AsViewable().SelectMany().Contains(lifetime, element, comparer);
  }

  [Pure]
  public static IReadonlyProperty<bool> Contains<T>(this IViewableSet<IViewableSource<T>> set, Lifetime lifetime, ISource<T> element, IEqualityComparer<T>? comparer = null) where T : notnull {
    return set.AsViewable().SelectMany().Contains(lifetime, element, comparer);
  }

}
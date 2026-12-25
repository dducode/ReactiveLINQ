using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class SelectManyExtensions {

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSource<T1> source, Func<Lifetime, T1, IViewableSource<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) {
    return new SelectManyViewableSource<T1, T2, T3>(source, sourceSelector, resultSelector);
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSource<T1> source, Func<T1, IViewableSource<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) {
    return source.SelectMany((_, x) => sourceSelector(x), (_, x, y) => resultSelector(x, y));
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableSource<T1> source, Func<T1, IViewableSource<T2>> sourceSelector) {
    return source.SelectMany(sourceSelector, (x, y) => y);
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableList<T1> list, Func<Lifetime, T1, IViewableList<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector)
    where T1 : notnull
    where T2 : notnull
    where T3 : notnull {
    return list.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableList<T1> list, Func<T1, IViewableList<T2>> sourceSelector, Func<T1, T2, T3> resultSelector)
    where T1 : notnull
    where T2 : notnull
    where T3 : notnull {
    return list.AsViewable().SelectMany((_, x) => sourceSelector(x).AsViewable(), (_, x, y) => resultSelector(x, y));
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSet<T1> source, Func<Lifetime, T1, IViewableSet<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector)
    where T1 : notnull
    where T2 : notnull
    where T3 : notnull {
    return source.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSet<T1> source, Func<T1, IViewableSet<T2>> sourceSelector, Func<T1, T2, T3> resultSelector)
    where T1 : notnull
    where T2 : notnull
    where T3 : notnull {
    return source.AsViewable().SelectMany((_, x) => sourceSelector(x).AsViewable(), (_, x, y) => resultSelector(x, y));
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableList<T1> source, Func<Lifetime, T1, IViewableList<T2>> selector)
    where T1 : notnull
    where T2 : notnull {
    return source.SelectMany(selector, (_, _, y) => y);
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableList<T1> source, Func<T1, IViewableList<T2>> selector)
    where T1 : notnull
    where T2 : notnull {
    return source.SelectMany((_, x) => selector(x));
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableSet<T1> source, Func<Lifetime, T1, IViewableSet<T2>> selector) where T1 : notnull where T2 : notnull {
    return source.SelectMany(selector, (_, _, y) => y);
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableSet<T1> source, Func<T1, IViewableSet<T2>> selector) where T1 : notnull where T2 : notnull {
    return source.SelectMany((_, x) => selector(x));
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableList<T1> list, Func<Lifetime, T1, IReadonlyProperty<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) where T1 : notnull {
    return list.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableList<T1> list, Func<T1, IReadonlyProperty<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) where T1 : notnull {
    return list.AsViewable().SelectMany((_, x) => sourceSelector(x).AsViewable(), (_, x, y) => resultSelector(x, y));
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSet<T1> set, Func<Lifetime, T1, IReadonlyProperty<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) where T1 : notnull {
    return set.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IViewableSet<T1> set, Func<T1, IReadonlyProperty<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) where T1 : notnull {
    return set.AsViewable().SelectMany((_, x) => sourceSelector(x).AsViewable(), (_, x, y) => resultSelector(x, y));
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableList<T1> list, Func<Lifetime, T1, IReadonlyProperty<T2>> sourceSelector) where T1 : notnull {
    return list.SelectMany(sourceSelector, (_, _, y) => y);
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableList<T1> list, Func<T1, IReadonlyProperty<T2>> sourceSelector) where T1 : notnull {
    return list.SelectMany((_, x) => sourceSelector(x));
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableSet<T1> set, Func<Lifetime, T1, IReadonlyProperty<T2>> sourceSelector) where T1 : notnull {
    return set.SelectMany(sourceSelector, (_, _, y) => y);
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IViewableSet<T1> set, Func<T1, IReadonlyProperty<T2>> sourceSelector) where T1 : notnull {
    return set.SelectMany((_, x) => sourceSelector(x));
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<Lifetime, T1, IViewableList<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) where T2 : notnull {
    return property.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<T1, IViewableList<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) where T2 : notnull {
    return property.SelectMany((_, x) => sourceSelector(x), (_, x, y) => resultSelector(x, y));
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IReadonlyProperty<T1> property, Func<T1, IViewableList<T2>> sourceSelector) where T2 : notnull {
    return property.SelectMany(sourceSelector, (x, y) => y);
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<Lifetime, T1, IViewableSet<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) where T2 : notnull {
    return property.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<T1, IViewableSet<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) where T2 : notnull {
    return property.SelectMany((_, x) => sourceSelector(x), (_, x, y) => resultSelector(x, y));
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IReadonlyProperty<T1> property, Func<T1, IViewableSet<T2>> sourceSelector) where T2 : notnull {
    return property.SelectMany(sourceSelector, (x, y) => y);
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<Lifetime, T1, IReadonlyProperty<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) where T2 : notnull {
    return property.AsViewable().SelectMany((lx, x) => sourceSelector(lx, x).AsViewable(), resultSelector);
  }

  public static IViewableSource<T3> SelectMany<T1, T2, T3>(this IReadonlyProperty<T1> property, Func<T1, IReadonlyProperty<T2>> sourceSelector, Func<T1, T2, T3> resultSelector) where T2 : notnull {
    return property.SelectMany((_, x) => sourceSelector(x), (_, x, y) => resultSelector(x, y));
  }

  public static IViewableSource<T2> SelectMany<T1, T2>(this IReadonlyProperty<T1> property, Func<T1, IReadonlyProperty<T2>> sourceSelector) where T2 : notnull {
    return property.SelectMany(sourceSelector, (x, y) => y);
  }

  public static IViewableSource<T> SelectMany<T>(this IViewableSource<IViewableSource<T>> source) where T : notnull {
    return source.SelectMany((_, s) => s, (_, _, y) => y);
  }

}
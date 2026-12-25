using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class SelectExtensions {

  public static ISource<T2> Select<T1, T2>(this ISource<T1> source, Func<T1, T2> selector) {
    return new SelectSource<T1, T2>(source, selector);
  }

  public static IViewableSource<T2> Select<T1, T2>(this IViewableSource<T1> source, Func<Lifetime, T1, T2> selector) {
    return new SelectViewableSource<T1, T2>(source, selector);
  }

  public static IViewableSource<T2> Select<T1, T2>(this IViewableSource<T1> source, Func<T1, T2> selector) {
    return source.Select((_, x) => selector(x));
  }

  public static IViewableSource<T2> Select<T1, T2>(this IReadonlyProperty<T1> property, Func<Lifetime, T1, T2> selector) {
    return property.AsViewable().Select(selector);
  }

  public static IViewableSource<T2> Select<T1, T2>(this IReadonlyProperty<T1> property, Func<T1, T2> selector) {
    return property.AsViewable().Select(selector);
  }

  public static IViewableSource<T2> Select<T1, T2>(this IViewableList<T1> list, Func<Lifetime, T1, T2> selector) where T1 : notnull where T2 : notnull {
    return list.AsViewable().Select(selector);
  }

  public static IViewableSource<T2> Select<T1, T2>(this IViewableList<T1> list, Func<T1, T2> selector) where T1 : notnull where T2 : notnull {
    return list.AsViewable().Select(selector);
  }

  public static IViewableSource<T2> Select<T1, T2>(this IViewableSet<T1> set, Func<Lifetime, T1, T2> selector) where T2 : notnull where T1 : notnull {
    return set.AsViewable().Select(selector);
  }

  public static IViewableSource<T2> Select<T1, T2>(this IViewableSet<T1> set, Func<T1, T2> selector) where T2 : notnull where T1 : notnull {
    return set.AsViewable().Select(selector);
  }

}
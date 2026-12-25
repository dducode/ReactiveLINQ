using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class WhereExtensions {

  public static ISource<T> Where<T>(this ISource<T> source, Func<T, bool> predicate) {
    return new WhereSource<T>(source, predicate);
  }

  public static IViewableSource<T> Where<T>(this IViewableSource<T> source, Func<T, bool> predicate) where T : notnull {
    return new WhereViewableSource<T>(source, predicate);
  }

  public static IViewableSource<T> Where<T>(this IReadonlyProperty<T> property, Func<T, bool> predicate) where T : notnull {
    return property.AsViewable().Where(predicate);
  }

  public static IViewableSource<T> Where<T>(this IViewableList<T> list, Func<T, bool> predicate) where T : notnull {
    return list.AsViewable().Where(predicate);
  }

  public static IViewableSource<T> Where<T>(this IViewableSet<T> set, Func<T, bool> predicate) where T : notnull {
    return set.AsViewable().Where(predicate);
  }

  public static IViewableSource<T> Where<T>(this IViewableSource<T> source, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return new WhereViewableSourceFlat<T>(source, predicate);
  }

  public static IViewableSource<T> Where<T>(this IViewableSource<T> source, Func<T, ISource<bool>> predicate) where T : notnull {
    return new WhereViewableSourceFlat<T>(source, (_, x) => predicate(x));
  }

  public static IViewableSource<T> Where<T>(this IReadonlyProperty<T> property, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return property.AsViewable().Where(predicate);
  }

  public static IViewableSource<T> Where<T>(this IReadonlyProperty<T> property, Func<T, ISource<bool>> predicate) where T : notnull {
    return property.AsViewable().Where(predicate);
  }

  public static IViewableSource<T> Where<T>(this IViewableList<T> list, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Where(predicate);
  }

  public static IViewableSource<T> Where<T>(this IViewableList<T> list, Func<T, ISource<bool>> predicate) where T : notnull {
    return list.AsViewable().Where(predicate);
  }

  public static IViewableSource<T> Where<T>(this IViewableSet<T> set, Func<Lifetime, T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Where(predicate);
  }

  public static IViewableSource<T> Where<T>(this IViewableSet<T> set, Func<T, ISource<bool>> predicate) where T : notnull {
    return set.AsViewable().Where(predicate);
  }

}
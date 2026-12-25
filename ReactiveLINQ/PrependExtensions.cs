using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class PrependExtensions {

  public static ISource<T> Prepend<T>(this ISource<T> source, T value) {
    return new PrependSource<T>(source, value);
  }

  public static IViewableSource<T> Prepend<T>(this IViewableSource<T> source, T value) {
    return new PrependViewableSource<T>(source, Lifetime.Eternal, value);
  }

  public static IViewableSource<T> Prepend<T>(this IViewableSource<T> source, Lifetime lifetime, T value) {
    return new PrependViewableSource<T>(source, lifetime, value);
  }

}
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class CrossExtensions {

  public static IViewableSource<T3> Cross<T1, T2, T3>(this IViewableSource<T1> source, IViewableSource<T2> other, Func<Lifetime, T1, T2, T3> composer) {
    return source.SelectMany((_, _) => other, composer);
  }

  public static IViewableSource<(T1, T2)> Cross<T1, T2>(this IViewableSource<T1> source, IViewableSource<T2> other) {
    return source.Cross(other, (_, x, y) => (x, y));
  }

}
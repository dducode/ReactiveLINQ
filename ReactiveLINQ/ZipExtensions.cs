using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class ZipExtensions {

  public static IViewableSource<T3> Zip<T1, T2, T3>(this IViewableSource<T1> source, IViewableSource<T2> other, Func<Lifetime, T1, T2, T3> resultSelector) {
    return new ZipSource<T1, T2, T3>(source, other, resultSelector);
  }

  public static IViewableSource<(T1, T2)> Zip<T1, T2>(this IViewableSource<T1> source, IViewableSource<T2> other) {
    return source.Zip(other, (_, x, y) => (x, y));
  }

}
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class AppendExtensions {

  public static ISource<T> Append<T>(this ISource<T> source, T value) {
    return new AppendSource<T>(source, value);
  }

  public static IViewableSource<T> Append<T>(this IViewableSource<T> source, T value) {
    return new AppendViewableSource<T>(source, Lifetime.Eternal, value);
  }

  public static IViewableSource<T> Append<T>(this IViewableSource<T> source, Lifetime lifetime, T value) {
    return new AppendViewableSource<T>(source, lifetime, value);
  }

}
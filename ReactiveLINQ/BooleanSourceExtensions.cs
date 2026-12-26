using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

public static class BooleanSourceExtensions {

  [Pure]
  public static ISource<bool> Not(this ISource<bool> source) {
    return new NotSource(source);
  }

  [Pure]
  public static IViewableSource<bool> Not(this IViewableSource<bool> source) {
    return new NotViewableSource(source);
  }

}
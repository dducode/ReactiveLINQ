using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

public static class Source {

  public static ISource<T> Empty<T>() {
    return EmptySource<T>.Instance;
  }

}
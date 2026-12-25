using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class PrependSource<T>(ISource<T> source, T value) : ISource<T> {

  void ISource<T>.Advise(Lifetime lifetime, Action<T> handler) {
    if (lifetime.IsNotAlive)
      return;

    try {
      handler(value);
    }
    catch (Exception e) {
      Log.Root.Error(e);
    }

    source.Advise(lifetime, handler);
  }

}
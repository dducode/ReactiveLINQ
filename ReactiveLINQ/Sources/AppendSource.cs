using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class AppendSource<T>(ISource<T> source, T value) : ISource<T> {

  void ISource<T>.Advise(Lifetime lifetime, Action<T> handler) {
    if (lifetime.IsNotAlive)
      return;

    source.Advise(lifetime, handler);

    try {
      handler(value);
    }
    catch (Exception e) {
      Log.Root.Error(e);
    }
  }

}
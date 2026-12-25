using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class SkipSource<T>(ISource<T> source, int count) : ISource<T> {

  void ISource<T>.Advise(Lifetime lifetime, Action<T> handler) {
    if (lifetime.IsNotAlive)
      return;

    var current = 0L;

    source.Advise(lifetime, x => {
      if (++current <= count)
        return;

      try {
        handler(x);
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    });
  }

}
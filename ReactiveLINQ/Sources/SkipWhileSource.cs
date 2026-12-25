using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class SkipWhileSource<T>(ISource<T> source, Func<T, bool> predicate) : ISource<T> {

  void ISource<T>.Advise(Lifetime lifetime, Action<T> handler) {
    if (lifetime.IsNotAlive)
      return;

    var lastResult = true;

    source.Advise(lifetime, x => {
      if (lastResult && predicate(x))
        return;

      lastResult = false;
      try {
        handler(x);
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    });
  }

}
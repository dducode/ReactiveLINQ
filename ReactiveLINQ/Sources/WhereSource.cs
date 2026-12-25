using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class WhereSource<T>(ISource<T> source, Func<T, bool> predicate) : ISource<T> {

  void ISource<T>.Advise(Lifetime lifetime, Action<T> handler) {
    if (lifetime.IsNotAlive)
      return;

    source.Advise(lifetime, x => {
      if (!predicate(x))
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
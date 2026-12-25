using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class WhereViewableSource<T>(IViewableSource<T> source, Func<T, bool> predicate) : IViewableSource<T> where T : notnull {

  void IViewableSource<T>.View(Lifetime lifetime, Action<Lifetime, T> handler) {
    if (lifetime.IsNotAlive)
      return;

    source.View(lifetime, (lx, x) => {
      lx.ThrowIfNotAlive();
      if (!predicate(x))
        return;

      try {
        handler(lx, x);
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    });
  }

}
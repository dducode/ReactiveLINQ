using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class SelectViewableSource<T1, T2>(IViewableSource<T1> source, Func<Lifetime, T1, T2> selector) : IViewableSource<T2> {

  void IViewableSource<T2>.View(Lifetime lifetime, Action<Lifetime, T2> handler) {
    if (lifetime.IsNotAlive)
      return;

    source.View(lifetime, (lx, x) => {
      lx.ThrowIfNotAlive();
      T2 result = selector(lx, x);

      try {
        handler(lx, result);
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    });
  }

}
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class NotViewableSource(IViewableSource<bool> source) : IViewableSource<bool> {

  void IViewableSource<bool>.View(Lifetime lifetime, Action<Lifetime, bool> handler) {
    if (lifetime.IsNotAlive)
      return;

    source.View(lifetime, (lx, value) => {
      lx.ThrowIfNotAlive();
      try {
        handler(lx, !value);
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    });
  }

}
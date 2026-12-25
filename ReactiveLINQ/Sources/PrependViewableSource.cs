using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class PrependViewableSource<T>(IViewableSource<T> source, Lifetime valueLifetime, T value) : IViewableSource<T> {

  void IViewableSource<T>.View(Lifetime lifetime, Action<Lifetime, T> handler) {
    if (lifetime.IsNotAlive)
      return;

    Lifetime intersect = valueLifetime.Intersect(lifetime);
    if (intersect.IsAlive) {
      try {
        handler(intersect, value);
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    }

    source.View(lifetime, handler);
  }

}
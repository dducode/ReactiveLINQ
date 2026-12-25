using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class AppendViewableSource<T>(IViewableSource<T> source, Lifetime valueLifetime, T value) : IViewableSource<T> {

  void IViewableSource<T>.View(Lifetime lifetime, Action<Lifetime, T> handler) {
    if (lifetime.IsNotAlive)
      return;

    source.View(lifetime, handler);
    Lifetime intersect = valueLifetime.Intersect(lifetime);
    if (!intersect.IsAlive)
      return;

    try {
      handler(intersect, value);
    }
    catch (Exception e) {
      Log.Root.Error(e);
    }
  }

}
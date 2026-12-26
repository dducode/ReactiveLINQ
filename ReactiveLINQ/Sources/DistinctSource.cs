using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class DistinctSource<T>(IViewableSource<T> source, IEqualityComparer<T> comparer) : IViewableSource<T> where T : notnull {

  void IViewableSource<T>.View(Lifetime lifetime, Action<Lifetime, T> handler) {
    if (lifetime.IsNotAlive)
      return;

    var sources = new Dictionary<T, int>(comparer);
    var lifetimes = new Dictionary<T, LifetimeDefinition>(comparer);

    source.View(lifetime, (lx, x) => {
      lx.ThrowIfNotAlive();

      LifetimeDefinition? def = null;

      if (!sources.ContainsKey(x)) {
        sources.Add(x, 1);
        lifetimes.Add(x, def = Lifetime.Define(lifetime));
      }
      else {
        sources[x]++;
      }

      if (def is not null) {
        try {
          handler(def.Lifetime, x);
        }
        catch (Exception e) {
          Log.Root.Error(e);
        }
      }

      lx.OnTermination(() => {
        if (--sources[x] > 0)
          return;

        LifetimeDefinition oldDef = lifetimes[x];
        lifetimes.Remove(x);
        sources.Remove(x);
        oldDef.Terminate();
      });
    });
  }

}
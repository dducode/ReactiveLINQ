using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class GroupBySource<T, TKey, TValue>(IViewableSource<T> source, Func<Lifetime, T, TKey> keySelector, Func<Lifetime, T, TValue> valueSelector, IEqualityComparer<TKey> keyComparer)
  : IViewableSource<IViewableGrouping<TKey, TValue>>
  where TKey : notnull
  where TValue : notnull {

  void IViewableSource<IViewableGrouping<TKey, TValue>>.View(Lifetime lifetime, Action<Lifetime, IViewableGrouping<TKey, TValue>> handler) {
    if (lifetime.IsNotAlive)
      return;

    var groups = new Dictionary<TKey, ViewableGroup<TKey, TValue>>(keyComparer);
    var lifetimes = new Dictionary<TKey, LifetimeDefinition>(keyComparer);

    source.View(lifetime, (lx, x) => {
      lx.ThrowIfNotAlive();
      TKey key = keySelector(lx, x);
      TValue value = valueSelector(lx, x);
      LifetimeDefinition? def = null;

      if (!groups.ContainsKey(key)) {
        lifetimes.Add(key, def = Lifetime.Define(lifetime));
        var grouping = new ViewableGroup<TKey, TValue>(key, value);
        groups.Add(key, grouping);
      }
      else {
        groups[key].Add(value);
      }

      if (def is not null) {
        try {
          handler(def.Lifetime, groups[key]);
        }
        catch (Exception e) {
          Log.Root.Error(e);
        }
      }

      lx.OnTermination(() => {
        groups[key].Remove(value);
        if (groups[key].Count != 0)
          return;

        LifetimeDefinition oldDef = lifetimes[key];
        lifetimes.Remove(key);
        groups.Remove(key);
        oldDef.Terminate();
      });
    });
  }

}
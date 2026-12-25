using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class GroupByViewableKeySource<T, TKey, TValue>(IViewableSource<T> source, Func<Lifetime, T, ISource<TKey>> keySelector, Func<Lifetime, T, TValue> valueSelector, IEqualityComparer<TKey> keyComparer)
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
      TValue value = valueSelector(lx, x);

      Maybe<TKey> oldKey = Maybe<TKey>.None;

      keySelector(lx, x).Advise(lx, key => {
        try {
          LifetimeDefinition? oldDef = null;
          LifetimeDefinition? newDef = null;

          if (oldKey.HasValue) {
            if (keyComparer.Equals(oldKey.Value, key))
              return;

            groups[oldKey.Value].Remove(value);

            if (groups[oldKey.Value].Count == 0) {
              oldDef = lifetimes[oldKey.Value];
              lifetimes.Remove(oldKey.Value);
              groups.Remove(oldKey.Value);
            }
          }

          if (!groups.ContainsKey(key)) {
            lifetimes.Add(key, newDef = Lifetime.Define(lifetime));
            groups.Add(key, new ViewableGroup<TKey, TValue>(key, value));
          }
          else {
            groups[key].Add(value);
          }

          try {
            oldDef?.Terminate();
          }
          catch (Exception e) {
            Log.Root.Error(e);
          }

          if (newDef == null)
            return;

          try {
            handler(newDef.Lifetime, groups[key]);
          }
          catch (Exception e) {
            Log.Root.Error(e);
          }
        }
        finally {
          oldKey = new Maybe<TKey>(key);
        }
      });

      lx.OnTermination(() => {
        if (!oldKey.HasValue)
          return;

        TKey key = oldKey.Value;

        groups[key].Remove(value);
        if (groups[key].Count > 0)
          return;

        LifetimeDefinition def = lifetimes[key];
        lifetimes.Remove(key);
        groups.Remove(key);
        def.Terminate();
      });
    });
  }

}
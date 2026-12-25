using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class GroupByViewableSource<T, TKey, TValue>(
  IViewableSource<T> source,
  Func<Lifetime, T, ISource<TKey>> keySelector,
  Func<Lifetime, T, ISource<TValue>> valueSelector,
  IEqualityComparer<TKey> keyComparer)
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
      Maybe<TKey> oldKey = Maybe<TKey>.None;
      Maybe<TValue> oldValue = Maybe<TValue>.None;

      ISource<TKey> keySource = keySelector(lx, x);
      ISource<TValue> valueSource = valueSelector(lx, x);

      keySource.Advise(lx, UpdateWithNewKey);
      valueSource.Advise(lx, UpdateWithNewValue);

      lx.OnTermination(() => {
        if (!oldKey.HasValue || !oldValue.HasValue)
          return;

        TKey key = oldKey.Value;
        TValue value = oldValue.Value;

        groups[key].Remove(value);
        if (groups[key].Count > 0)
          return;

        LifetimeDefinition def = lifetimes[key];
        lifetimes.Remove(key);
        groups.Remove(key);
        def.Terminate();
      });
      return;

      void UpdateWithNewKey(TKey newKey) {
        try {
          if (!oldValue.HasValue)
            return;

          LifetimeDefinition? oldDef = null;
          LifetimeDefinition? newDef = null;

          if (oldKey.HasValue) {
            if (keyComparer.Equals(oldKey.Value, newKey))
              return;

            groups[oldKey.Value].Remove(oldValue.Value);

            if (groups[oldKey.Value].Count == 0) {
              oldDef = lifetimes[oldKey.Value];
              lifetimes.Remove(oldKey.Value);
              groups.Remove(oldKey.Value);
            }
          }

          if (!groups.ContainsKey(newKey)) {
            lifetimes.Add(newKey, newDef = Lifetime.Define(lifetime));
            groups.Add(newKey, new ViewableGroup<TKey, TValue>(newKey, oldValue.Value));
          }
          else {
            groups[newKey].Add(oldValue.Value);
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
            handler(newDef.Lifetime, groups[newKey]);
          }
          catch (Exception e) {
            Log.Root.Error(e);
          }
        }
        finally {
          oldKey = new Maybe<TKey>(newKey);
        }
      }

      void UpdateWithNewValue(TValue newValue) {
        try {
          if (!oldKey.HasValue)
            return;

          if (!oldValue.HasValue) {
            if (!groups.ContainsKey(oldKey.Value)) {
              LifetimeDefinition def = Lifetime.Define(lifetime);
              lifetimes.Add(oldKey.Value, def);
              var group = new ViewableGroup<TKey, TValue>(oldKey.Value, newValue);
              groups.Add(oldKey.Value, group);

              try {
                handler(def.Lifetime, group);
              }
              catch (Exception e) {
                Log.Root.Error(e);
              }
            }
            else {
              groups[oldKey.Value].Add(newValue);
            }

            return;
          }

          if (EqualityComparer<TValue>.Default.Equals(oldValue.Value, newValue))
            return;

          groups[oldKey.Value].Remove(oldValue.Value);
          groups[oldKey.Value].Add(newValue);
        }
        finally {
          oldValue = new Maybe<TValue>(newValue);
        }
      }
    });
  }

}
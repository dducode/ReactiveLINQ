using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class GroupByViewableValueSource<T, TKey, TValue>(IViewableSource<T> source, Func<Lifetime, T, TKey> keySelector, Func<Lifetime, T, ISource<TValue>> valueSelector, IEqualityComparer<TKey> keyComparer)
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

      Maybe<TValue> oldValue = Maybe<TValue>.None;

      valueSelector(lx, x).Advise(lx, value => {
        try {
          if (!oldValue.HasValue) {
            if (!groups.ContainsKey(key)) {
              LifetimeDefinition def = Lifetime.Define(lifetime);
              lifetimes.Add(key, def);
              var grouping = new ViewableGroup<TKey, TValue>(key, value);
              groups.Add(key, grouping);

              try {
                handler(def.Lifetime, grouping);
              }
              catch (Exception e) {
                Log.Root.Error(e);
              }
            }
            else {
              groups[key].Add(value);
            }

            return;
          }

          if (EqualityComparer<TValue>.Default.Equals(oldValue.Value, value))
            return;

          groups[key].Remove(oldValue.Value);
          groups[key].Add(value);
        }
        finally {
          oldValue = new Maybe<TValue>(value);
        }
      });

      lx.OnTermination(() => {
        if (!oldValue.HasValue)
          return;

        groups[key].Remove(oldValue.Value);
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
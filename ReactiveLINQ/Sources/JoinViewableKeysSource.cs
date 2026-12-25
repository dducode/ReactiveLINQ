using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class JoinViewableKeysSource<TOuter, TInner, TKey, TResult>(
  IViewableSource<TOuter> outer,
  IViewableSource<TInner> inner,
  Func<Lifetime, TOuter, ISource<TKey>> outerKeySelector,
  Func<Lifetime, TInner, ISource<TKey>> innerKeySelector,
  Func<Lifetime, TOuter, TInner, TResult> resultSelector,
  IEqualityComparer<TKey> keyComparer) : IViewableSource<TResult>
  where TOuter : notnull
  where TInner : notnull {

  void IViewableSource<TResult>.View(Lifetime lifetime, Action<Lifetime, TResult> handler) {
    if (lifetime.IsNotAlive)
      return;

    outer.Cross(inner).View(lifetime, (pairLifetime, pair) => {
      pairLifetime.ThrowIfNotAlive();
      (TOuter x, TInner y) = pair;
      ISource<TKey> outerKeySource = outerKeySelector(pairLifetime, x);
      ISource<TKey> innerKeySource = innerKeySelector(pairLifetime, y);
      var keyLifetimes = new SequentialLifetimes(pairLifetime);

      Maybe<TKey> oldOuterKey = Maybe<TKey>.None;
      Maybe<TKey> oldInnerKey = Maybe<TKey>.None;

      outerKeySource.Advise(pairLifetime, outerKey => {
        try {
          if (!oldInnerKey.HasValue)
            return;

          Lifetime next = keyLifetimes.Next();
          if (!keyComparer.Equals(oldInnerKey.Value, outerKey))
            return;

          TResult result = resultSelector(next, x, y);
          try {
            handler(next, result);
          }
          catch (Exception e) {
            Log.Root.Error(e);
          }
        }
        finally {
          oldOuterKey = new Maybe<TKey>(outerKey);
        }
      });

      innerKeySource.Advise(pairLifetime, innerKey => {
        try {
          if (!oldOuterKey.HasValue)
            return;

          Lifetime next = keyLifetimes.Next();
          if (!keyComparer.Equals(innerKey, oldOuterKey.Value))
            return;

          TResult result = resultSelector(next, x, y);
          try {
            handler(next, result);
          }
          catch (Exception e) {
            Log.Root.Error(e);
          }
        }
        finally {
          oldInnerKey = new Maybe<TKey>(innerKey);
        }
      });
    });
  }

}
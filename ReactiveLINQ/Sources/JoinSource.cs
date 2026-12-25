using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class JoinSource<TOuter, TInner, TKey, TResult>(
  IViewableSource<TOuter> outer,
  IViewableSource<TInner> inner,
  Func<Lifetime, TOuter, TKey> outerKeySelector,
  Func<Lifetime, TInner, TKey> innerKeySelector,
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
      if (!keyComparer.Equals(outerKeySelector(pairLifetime, x), innerKeySelector(pairLifetime, y)))
        return;

      TResult result = resultSelector(pairLifetime, x, y);
      try {
        handler(pairLifetime, result);
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    });
  }

}
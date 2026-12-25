using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class JoinViewableInnerKeySource<TOuter, TInner, TKey, TResult>(
  IViewableSource<TOuter> outer,
  IViewableSource<TInner> inner,
  Func<Lifetime, TOuter, TKey> outerKeySelector,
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
      TKey outerKey = outerKeySelector(pairLifetime, x);
      ISource<TKey> innerKeySource = innerKeySelector(pairLifetime, y);
      var keyLifetimes = new SequentialLifetimes(pairLifetime);

      innerKeySource.Advise(pairLifetime, innerKey => {
        Lifetime next = keyLifetimes.Next();
        if (!keyComparer.Equals(outerKey, innerKey))
          return;

        TResult result = resultSelector(next, x, y);
        try {
          handler(next, result);
        }
        catch (Exception e) {
          Log.Root.Error(e);
        }
      });
    });
  }

}
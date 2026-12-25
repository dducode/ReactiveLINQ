using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class JoinViewableOuterKeySource<TOuter, TInner, TKey, TResult>(
  IViewableSource<TOuter> outer,
  IViewableSource<TInner> inner,
  Func<Lifetime, TOuter, ISource<TKey>> outerKeySelector,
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
      ISource<TKey> outerKeySource = outerKeySelector(pairLifetime, x);
      TKey innerKey = innerKeySelector(pairLifetime, y);
      var keyLifetimes = new SequentialLifetimes(pairLifetime);

      outerKeySource.Advise(pairLifetime, outerKey => {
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
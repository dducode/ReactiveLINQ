using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class WhereViewableSourceFlat<T>(IViewableSource<T> source, Func<Lifetime, T, ISource<bool>> predicate) : IViewableSource<T> where T : notnull {

  void IViewableSource<T>.View(Lifetime lifetime, Action<Lifetime, T> handler) {
    if (lifetime.IsNotAlive)
      return;

    source.View(lifetime, (lx, x) => {
      lx.ThrowIfNotAlive();
      var old = false;
      var lifetimes = new SequentialLifetimes(lx);

      predicate(lx, x).Advise(lx, value => {
        if (value == old)
          return;

        old = value;
        Lifetime next = lifetimes.Next();
        if (!value)
          return;

        try {
          handler(next, x);
        }
        catch (Exception e) {
          Log.Root.Error(e);
        }
      });
    });
  }

}
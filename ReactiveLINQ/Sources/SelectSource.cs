using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class SelectSource<T1, T2>(ISource<T1> source, Func<T1, T2> selector) : ISource<T2> {

  void ISource<T2>.Advise(Lifetime lifetime, Action<T2> handler) {
    if (lifetime.IsNotAlive)
      return;

    source.Advise(lifetime, x => {
      T2 result = selector(x);

      try {
        handler(result);
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    });
  }

}
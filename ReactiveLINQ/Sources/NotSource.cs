using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class NotSource(ISource<bool> source) : ISource<bool> {

  void ISource<bool>.Advise(Lifetime lifetime, Action<bool> handler) {
    if (lifetime.IsNotAlive)
      return;

    source.Advise(lifetime, x => {
      try {
        handler(!x);
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    });
  }

}
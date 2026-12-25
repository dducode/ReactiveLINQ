using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class ConcatSource<T>(ISource<T> first, ISource<T> second) : ISource<T> {

  void ISource<T>.Advise(Lifetime lifetime, Action<T> handler) {
    if (lifetime.IsNotAlive)
      return;

    first.Advise(lifetime, handler);
    second.Advise(lifetime, handler);
  }

}
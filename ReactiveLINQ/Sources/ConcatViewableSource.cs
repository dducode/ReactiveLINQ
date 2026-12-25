using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class ConcatViewableSource<T>(IViewableSource<T> first, IViewableSource<T> second) : IViewableSource<T> {

  void IViewableSource<T>.View(Lifetime lifetime, Action<Lifetime, T> handler) {
    if (lifetime.IsNotAlive)
      return;

    first.View(lifetime, handler);
    second.View(lifetime, handler);
  }

}
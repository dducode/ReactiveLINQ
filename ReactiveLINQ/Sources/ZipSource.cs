using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class ZipSource<T1, T2, T3>(IViewableSource<T1> first, IViewableSource<T2> second, Func<Lifetime, T1, T2, T3> resultSelector) : IViewableSource<T3> {

  void IViewableSource<T3>.View(Lifetime lifetime, Action<Lifetime, T3> handler) {
    if (lifetime.IsNotAlive)
      return;

    var firstQueue = new Queue<(Lifetime lx, T1 x)>();
    var secondQueue = new Queue<(Lifetime ly, T2 y)>();

    first.View(lifetime, (lx, x) => {
      lx.ThrowIfNotAlive();
      while (secondQueue.Count > 0) {
        (Lifetime ly, T2 y) = secondQueue.Dequeue();
        if (ly.IsNotAlive)
          continue;

        Lifetime intersect = lx.Intersect(ly);

        try {
          handler(intersect, resultSelector(intersect, x, y));
        }
        catch (Exception e) {
          Log.Root.Error(e);
        }

        return;
      }

      firstQueue.Enqueue((lx, x));
    });

    second.View(lifetime, (ly, y) => {
      ly.ThrowIfNotAlive();
      while (firstQueue.Count > 0) {
        (Lifetime lx, T1 x) = firstQueue.Dequeue();
        if (lx.IsNotAlive)
          continue;

        Lifetime intersect = ly.Intersect(lx);

        try {
          handler(intersect, resultSelector(intersect, x, y));
        }
        catch (Exception e) {
          Log.Root.Error(e);
        }

        return;
      }

      secondQueue.Enqueue((ly, y));
    });
  }

}
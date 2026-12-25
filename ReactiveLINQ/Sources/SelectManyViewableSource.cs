using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class SelectManyViewableSource<T1, T2, T3>(IViewableSource<T1> source, Func<Lifetime, T1, IViewableSource<T2>> sourceSelector, Func<Lifetime, T1, T2, T3> resultSelector) : IViewableSource<T3> {

  void IViewableSource<T3>.View(Lifetime lifetime, Action<Lifetime, T3> handler) {
    if (lifetime.IsNotAlive)
      return;

    source.View(lifetime, (lx, x) => {
      lx.ThrowIfNotAlive();
      sourceSelector(lx, x).View(lx, (ly, y) => {
        ly.ThrowIfNotAlive();
        T3 result = resultSelector(ly, x, y);

        try {
          handler(ly, result);
        }
        catch (Exception e) {
          Log.Root.Error(e);
        }
      });
    });
  }

}
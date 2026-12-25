using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class ListToViewableOperator<T>(IViewableList<T> list) : IViewableSource<T> where T : notnull {

  public void View(Lifetime lifetime, Action<Lifetime, T> handler) {
    list.View(lifetime, (lx, _, x) => handler(lx, x));
  }

}
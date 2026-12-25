using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class SetToViewableOperator<T>(IViewableSet<T> set) : IViewableSource<T> where T : notnull {

  void IViewableSource<T>.View(Lifetime lifetime, Action<Lifetime, T> handler) {
    set.View(lifetime, handler);
  }

}
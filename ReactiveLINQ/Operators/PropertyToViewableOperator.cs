using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class PropertyToViewableOperator<T>(IReadonlyProperty<T> property) : IViewableSource<T> {

  void IViewableSource<T>.View(Lifetime lifetime, Action<Lifetime, T> handler) {
    property.View(lifetime, handler);
  }

}
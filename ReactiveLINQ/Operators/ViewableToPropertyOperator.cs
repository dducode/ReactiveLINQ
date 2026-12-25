using JetBrains.Collections.Viewable;
using JetBrains.Core;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class ViewableToPropertyOperator<T> : IReadonlyProperty<T> {

  ISource<T> IReadonlyProperty<T>.Change => _storage.Change;
  Maybe<T> IReadonlyProperty<T>.Maybe => _storage.Maybe;
  T IReadonlyProperty<T>.Value => _storage.Value;

  private readonly ViewableProperty<T> _storage = new();

  public ViewableToPropertyOperator(IViewableSource<T> source, Lifetime lifetime) {
    source.View(lifetime, (_, x) => _storage.Value = x);
  }

  void ISource<T>.Advise(Lifetime lifetime, Action<T> handler) {
    if (lifetime.IsNotAlive)
      return;

    _storage.Advise(lifetime, handler);
  }

}
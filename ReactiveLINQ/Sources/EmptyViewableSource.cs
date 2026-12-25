using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class EmptyViewableSource<T> : IViewableSource<T> {

  internal static EmptyViewableSource<T> Instance { get; } = new();

  private EmptyViewableSource() { }

  void IViewableSource<T>.View(Lifetime lifetime, Action<Lifetime, T> handler) { }

}
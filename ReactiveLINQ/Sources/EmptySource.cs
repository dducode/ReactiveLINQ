using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class EmptySource<T> : ISource<T> {

  internal static EmptySource<T> Instance { get; } = new();

  private EmptySource() { }

  void ISource<T>.Advise(Lifetime lifetime, Action<T> handler) { }

}
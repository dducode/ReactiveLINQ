using JetBrains.Lifetimes;

namespace Linq.Reactive;

public interface IViewableSource<out T> {

  void View(Lifetime lifetime, Action<Lifetime, T> handler);

}
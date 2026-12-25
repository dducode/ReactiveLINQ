using JetBrains.Lifetimes;

namespace Linq.Reactive;

/// <summary>Represents a source that tracks how long each element is present.</summary>
/// <typeparam name="T">The type of the elements.</typeparam>
public interface IViewableSource<out T> {

  /// <summary>Observes the elements currently present and those that appear during the observation.</summary>
  /// <param name="lifetime">The lifetime of the observation. Ending it also ends all active element lifetimes.</param>
  /// <param name="handler">Called once per occurrence with its lifetime and value.</param>
  /// <remarks>
  /// An element's lifetime ends when it leaves the view or the observation ends, whichever comes first.
  /// Use that lifetime for subscriptions or cleanup tied to the element.
  /// </remarks>
  void View(Lifetime lifetime, Action<Lifetime, T> handler);

}
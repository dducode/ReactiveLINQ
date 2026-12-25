using JetBrains.Collections.Viewable;

namespace Linq.Reactive.Collections;

/// <summary>Represents a read-only set that exposes element lifetimes and membership changes.</summary>
/// <typeparam name="T">The type of the elements.</typeparam>
public interface IReadonlyViewableSet<T> : IReadOnlyCollection<T>, IViewableSource<T>, ISource<SetEvent<T>> {

  /// <summary>Determines whether the set currently contains the specified value.</summary>
  /// <param name="value">The value to look up.</param>
  /// <returns><see langword="true"/> if the set contains an equal element, otherwise <see langword="false"/>.</returns>
  bool Contains(T value);

}
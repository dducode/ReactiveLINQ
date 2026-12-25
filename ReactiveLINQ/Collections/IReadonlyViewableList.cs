using JetBrains.Collections.Viewable;

namespace Linq.Reactive.Collections;

/// <summary>Represents a read-only list that exposes element lifetimes and indexed change events.</summary>
/// <typeparam name="T">The type of the elements.</typeparam>
public interface IReadonlyViewableList<T> : IReadOnlyList<T>, IViewableSource<T>, ISource<ListEvent<T>> where T : notnull;
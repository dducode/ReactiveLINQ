using JetBrains.Collections.Viewable;

namespace Linq.Reactive.Collections;

/// <summary>Represents a read-only dictionary that reports changes to its entries.</summary>
/// <typeparam name="K">The type of the keys.</typeparam>
/// <typeparam name="V">The type of the values.</typeparam>
public interface IReadonlyViewableMap<K, V> : IReadOnlyDictionary<K, V>, ISource<MapEvent<K, V>> where K : notnull;
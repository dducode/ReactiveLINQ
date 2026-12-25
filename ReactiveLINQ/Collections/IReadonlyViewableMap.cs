using JetBrains.Collections.Viewable;

namespace Linq.Reactive.Collections;

public interface IReadonlyViewableMap<K, V> : IReadOnlyDictionary<K, V>, ISource<MapEvent<K, V>> where K : notnull;
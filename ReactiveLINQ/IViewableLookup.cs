using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

/// <summary>Provides access to groups by key and exposes the groups as a viewable source.</summary>
/// <typeparam name="TKey">The type of the group keys.</typeparam>
/// <typeparam name="TValue">The type of the values in each group.</typeparam>
public interface IViewableLookup<TKey, TValue> : ILookup<TKey, TValue>, IViewableSource<IViewableGrouping<TKey, TValue>>, ISource<GroupingEvent<TKey, TValue>> {

  /// <summary>Gets the group currently associated with the specified key.</summary>
  /// <param name="key">The key to look up.</param>
  /// <value>The current group, or an empty source if the key is absent.</value>
  /// <remarks>Read the indexer again to obtain a group created later for the same key.</remarks>
  new IViewableSource<TValue> this[TKey key] { get; }

}
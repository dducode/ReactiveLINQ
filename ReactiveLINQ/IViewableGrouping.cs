using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

/// <summary>Represents a group of values with a common key and observable membership changes.</summary>
/// <typeparam name="TKey">The type of the group key.</typeparam>
/// <typeparam name="TValue">The type of the values in the group.</typeparam>
public interface IViewableGrouping<out TKey, TValue> : IGrouping<TKey, TValue>, IViewableSource<TValue>, ISource<GroupEvent<TValue>>;
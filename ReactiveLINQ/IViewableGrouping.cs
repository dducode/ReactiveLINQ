using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

public interface IViewableGrouping<out TKey, TValue> : IGrouping<TKey, TValue>, IViewableSource<TValue>, ISource<GroupEvent<TValue>>;
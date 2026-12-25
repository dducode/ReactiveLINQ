using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

public interface IViewableLookup<TKey, TValue> : ILookup<TKey, TValue>, IViewableSource<IViewableGrouping<TKey, TValue>>, ISource<GroupingEvent<TKey, TValue>> {

  new IViewableSource<TValue> this[TKey key] { get; }

}
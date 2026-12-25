using JetBrains.Collections.Viewable;

namespace Linq.Reactive.Collections;

public interface IReadonlyViewableSet<T> : IReadOnlyCollection<T>, IViewableSource<T>, ISource<SetEvent<T>> {

  bool Contains(T value);

}
using JetBrains.Collections.Viewable;

namespace Linq.Reactive.Collections;

public interface IReadonlyViewableList<T> : IReadOnlyList<T>, IViewableSource<T>, ISource<ListEvent<T>> where T : notnull;
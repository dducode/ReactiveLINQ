using JetBrains.Collections.Viewable;

namespace Linq.Reactive.Tests;

internal sealed class GroupEntry<TKey, TValue>(TKey key, TValue value) {

  public ViewableProperty<TKey> Key { get; } = new(key);
  public ViewableProperty<TValue> Value { get; } = new(value);

}
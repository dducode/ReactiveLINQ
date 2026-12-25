using JetBrains.Collections.Viewable;

namespace Linq.Reactive.Tests;

internal sealed class Entry<T>(T? defaultValue = default) {

  public ViewableProperty<T?> Value { get; } = new(defaultValue);

}
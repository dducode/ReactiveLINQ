using JetBrains.Collections.Viewable;

namespace Linq.Reactive.Tests;

internal sealed class Group<T> where T : notnull {

  public ViewableList<T> Items { get; } = [];

}
using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

public readonly struct GroupEvent<T> {

  public AddRemove Kind { get; }
  public T Value { get; }

  private GroupEvent(AddRemove kind, T value) {
    Kind = kind;
    Value = value;
  }

  public static GroupEvent<T> Add(T value) {
    return new GroupEvent<T>(AddRemove.Add, value);
  }

  public static GroupEvent<T> Remove(T value) {
    return new GroupEvent<T>(AddRemove.Remove, value);
  }

}
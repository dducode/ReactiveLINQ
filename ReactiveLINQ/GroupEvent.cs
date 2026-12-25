using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

/// <summary>Reports the addition or removal of a value in a group.</summary>
/// <typeparam name="T">The type of the values in the group.</typeparam>
public readonly struct GroupEvent<T> {

  /// <summary>Gets whether the value was added or removed.</summary>
  public AddRemove Kind { get; }
  /// <summary>Gets the value affected by the change.</summary>
  public T Value { get; }

  private GroupEvent(AddRemove kind, T value) {
    Kind = kind;
    Value = value;
  }

  /// <summary>Creates an event for a value added to a group.</summary>
  /// <param name="value">The value added to the group.</param>
  /// <returns>An event with a change kind of <see cref="AddRemove.Add"/>.</returns>
  public static GroupEvent<T> Add(T value) {
    return new GroupEvent<T>(AddRemove.Add, value);
  }

  /// <summary>Creates an event for a value removed from a group.</summary>
  /// <param name="value">The value removed from the group.</param>
  /// <returns>An event with a change kind of <see cref="AddRemove.Remove"/>.</returns>
  public static GroupEvent<T> Remove(T value) {
    return new GroupEvent<T>(AddRemove.Remove, value);
  }

}
using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

/// <summary>Reports the addition or removal of a group in a lookup.</summary>
/// <typeparam name="K">The type of the group key.</typeparam>
/// <typeparam name="V">The type of the values in the group.</typeparam>
public readonly struct GroupingEvent<K, V> {

  /// <summary>Gets whether the group was added or removed.</summary>
  public AddRemove Kind { get; }
  /// <summary>Gets the group affected by the change.</summary>
  public IViewableGrouping<K, V> Group { get; }

  private GroupingEvent(AddRemove kind, IViewableGrouping<K, V> group) {
    Kind = kind;
    Group = group;
  }

  /// <summary>Creates an event for a group added to a lookup.</summary>
  /// <param name="value">The group added to the lookup.</param>
  /// <returns>An event with a change kind of <see cref="AddRemove.Add"/>.</returns>
  public static GroupingEvent<K, V> Add(IViewableGrouping<K, V> value) {
    return new GroupingEvent<K, V>(AddRemove.Add, value);
  }

  /// <summary>Creates an event for a group removed from a lookup.</summary>
  /// <param name="value">The group removed from the lookup.</param>
  /// <returns>An event with a change kind of <see cref="AddRemove.Remove"/>.</returns>
  public static GroupingEvent<K, V> Remove(IViewableGrouping<K, V> value) {
    return new GroupingEvent<K, V>(AddRemove.Remove, value);
  }

}
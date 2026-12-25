using JetBrains.Collections.Viewable;

namespace Linq.Reactive;

public readonly struct GroupingEvent<K, V> {

  public AddRemove Kind { get; }
  public IViewableGrouping<K, V> Group { get; }

  private GroupingEvent(AddRemove kind, IViewableGrouping<K, V> group) {
    Kind = kind;
    Group = group;
  }

  public static GroupingEvent<K, V> Add(IViewableGrouping<K, V> value) {
    return new GroupingEvent<K, V>(AddRemove.Add, value);
  }

  public static GroupingEvent<K, V> Remove(IViewableGrouping<K, V> value) {
    return new GroupingEvent<K, V>(AddRemove.Remove, value);
  }

}
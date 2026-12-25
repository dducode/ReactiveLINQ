using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

/// <summary>Provides lifetime-based observation of groups in a lookup.</summary>
public static class ViewableLookupExtensions {

  /// <summary>Observes the groups already in the lookup and any groups added during the observation.</summary>
  /// <typeparam name="K">The type of the group key.</typeparam>
  /// <typeparam name="V">The type of the values in the group.</typeparam>
  /// <param name="lookup">The lookup to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="handler">Receives each group's lifetime and the group itself.</param>
  /// <remarks>Removing a group ends its lifetime. Adding a group under the same key starts a new lifetime.</remarks>
  public static void View<K, V>(this IViewableLookup<K, V> lookup, Lifetime lifetime, Action<Lifetime, IViewableGrouping<K, V>> handler) {
    var lifetimes = new Dictionary<K, LifetimeDefinition>();

    lookup.Advise(lifetime, lookupEvent => {
      switch (lookupEvent.Kind) {
        case AddRemove.Add:
          LifetimeDefinition def = Lifetime.Define(lifetime);
          lifetimes.Add(lookupEvent.Group.Key, def);
          handler(def.Lifetime, lookupEvent.Group);
          break;
        case AddRemove.Remove:
          def = lifetimes[lookupEvent.Group.Key];
          lifetimes.Remove(lookupEvent.Group.Key);
          def.Terminate();
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    });
  }

}
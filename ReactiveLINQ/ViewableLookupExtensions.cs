using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

public static class ViewableLookupExtensions {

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
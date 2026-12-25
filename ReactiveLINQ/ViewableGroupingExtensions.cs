using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

/// <summary>Provides lifetime-based observation of values in a group.</summary>
public static class ViewableGroupingExtensions {

  /// <summary>Observes each occurrence of a value in the group.</summary>
  /// <typeparam name="K">The type of the group key.</typeparam>
  /// <typeparam name="V">The type of the values in the group.</typeparam>
  /// <param name="grouping">The group to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="handler">Receives the lifetime and value of each occurrence.</param>
  /// <remarks>Each removal ends the oldest active lifetime for an equal value.</remarks>
  public static void View<K, V>(this IViewableGrouping<K, V> grouping, Lifetime lifetime, Action<Lifetime, V> handler) where V : notnull {
    var lifetimes = new Dictionary<V, object>();

    grouping.Advise(lifetime, groupEvent => {
      switch (groupEvent.Kind) {
        case AddRemove.Add:
          LifetimeDefinition def = Lifetime.Define(lifetime);
          if (!lifetimes.TryAdd(groupEvent.Value, def)) {
            switch (lifetimes[groupEvent.Value]) {
              case LifetimeDefinition other:
                var queue = new Queue<LifetimeDefinition>();
                queue.Enqueue(other);
                queue.Enqueue(def);
                lifetimes[groupEvent.Value] = queue;
                break;
              case Queue<LifetimeDefinition> defs:
                defs.Enqueue(def);
                break;
              default:
                throw new InvalidOperationException();
            }
          }

          handler(def.Lifetime, groupEvent.Value);
          break;
        case AddRemove.Remove:
          switch (lifetimes[groupEvent.Value]) {
            case LifetimeDefinition definition:
              def = definition;
              lifetimes.Remove(groupEvent.Value);
              break;
            case Queue<LifetimeDefinition> definitions:
              def = definitions.Dequeue();
              if (definitions.Count == 0)
                lifetimes.Remove(groupEvent.Value);
              break;
            default:
              throw new InvalidOperationException();
          }

          def.Terminate();
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    });
  }

}
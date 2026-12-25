using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive.Collections;

/// <summary>Provides methods for observing read-only collections.</summary>
public static class ReadonlyCollectionsExtensions {

  /// <summary>Reports list changes as additions and removals.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="handler">Receives the change kind, the affected index, and the element added or removed.</param>
  /// <remarks>An update reports a removal of the old value followed by an addition of the new value at the same index.</remarks>
  public static void AdviseAddRemove<T>(this IReadonlyViewableList<T> list, Lifetime lifetime, Action<AddRemove, int, T> handler) where T : notnull {
    list.Advise(lifetime, listEvent => {
      switch (listEvent.Kind) {
        case AddUpdateRemove.Add:
          handler(AddRemove.Add, listEvent.Index, listEvent.NewValue!);
          break;
        case AddUpdateRemove.Update:
          handler(AddRemove.Remove, listEvent.Index, listEvent.OldValue!);
          handler(AddRemove.Add, listEvent.Index, listEvent.NewValue!);
          break;
        case AddUpdateRemove.Remove:
          handler(AddRemove.Remove, listEvent.Index, listEvent.OldValue!);
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    });
  }

  /// <summary>Observes each list element together with its lifetime and initial index.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <param name="list">The list to observe.</param>
  /// <param name="lifetime">The lifetime of the observation.</param>
  /// <param name="handler">Receives the element's lifetime, its index when first observed, and its value.</param>
  /// <remarks>
  /// Removing or replacing an element ends its lifetime. A replacement gets a new lifetime.
  /// Index shifts alone do not trigger another call to <paramref name="handler"/>.
  /// </remarks>
  public static void View<T>(this IReadonlyViewableList<T> list, Lifetime lifetime, Action<Lifetime, int, T> handler) where T : notnull {
    var lifetimes = new List<LifetimeDefinition>();

    list.AdviseAddRemove(lifetime, (kind, i, x) => {
      switch (kind) {
        case AddRemove.Add: {
          LifetimeDefinition def = Lifetime.Define(lifetime);
          lifetimes.Insert(i, def);
          handler(def.Lifetime, i, x);
          break;
        }
        case AddRemove.Remove: {
          LifetimeDefinition def = lifetimes[i];
          lifetimes.RemoveAt(i);
          def.Terminate();
          break;
        }
        default:
          throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
      }
    });
  }

}
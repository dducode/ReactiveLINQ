using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive.Collections;

public static class ReadonlyCollectionsExtensions {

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
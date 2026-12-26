using System.Collections;
using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class ViewableGroup<TKey, TValue> : IViewableGrouping<TKey, TValue> where TValue : notnull {

  internal int Count => _storage.Count;
  TKey IGrouping<TKey, TValue>.Key => _key;

  private readonly TKey _key;
  private readonly List<TValue> _storage;
  private readonly Signal<GroupEvent<TValue>> _change = new();

  internal ViewableGroup(TKey key, TValue value) {
    _key = key;
    _storage = [value];
  }

  public IEnumerator<TValue> GetEnumerator() {
    return _storage.GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() {
    return GetEnumerator();
  }

  public void Advise(Lifetime lifetime, Action<GroupEvent<TValue>> handler) {
    foreach (TValue value in _storage) {
      try {
        handler(GroupEvent<TValue>.Add(value));
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    }

    _change.Advise(lifetime, handler);
  }

  public void View(Lifetime lifetime, Action<Lifetime, TValue> handler) {
    var lifetimes = new Dictionary<TValue, object>();

    Advise(lifetime, groupEvent => {
      switch (groupEvent.Kind) {
        case AddRemove.Add:
          LifetimeDefinition def = Lifetime.Define(lifetime);
          if (lifetimes.ContainsKey(groupEvent.Value)) {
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
          else {
            lifetimes.Add(groupEvent.Value, def);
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

  internal void Add(TValue value) {
    if (value == null)
      throw new ArgumentNullException(nameof(value));

    _storage.Add(value);
    _change.Fire(GroupEvent<TValue>.Add(value));
  }

  internal bool Remove(TValue value) {
    if (value == null)
      throw new ArgumentNullException(nameof(value));

    if (_storage.Remove(value)) {
      _change.Fire(GroupEvent<TValue>.Remove(value));
      return true;
    }

    return false;
  }

}
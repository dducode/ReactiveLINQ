using System.Collections;
using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class ViewableGroup<TKey, TValue> : IViewableGrouping<TKey, TValue> {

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
    var lifetimes = new List<LifetimeDefinition>();

    Advise(lifetime, groupEvent => {
      switch (groupEvent.Kind) {
        case AddRemove.Add: {
          LifetimeDefinition def = Lifetime.Define(lifetime);
          lifetimes.Add(def);
          handler(def.Lifetime, groupEvent.Value);
          break;
        }
        case AddRemove.Remove: {
          int i = _storage.IndexOf(groupEvent.Value);
          LifetimeDefinition def = lifetimes[i];
          lifetimes.RemoveAt(i);
          def.Terminate();
          break;
        }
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
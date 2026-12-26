using System.Collections;
using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;

namespace Linq.Reactive;

internal sealed class ViewableLookup<TKey, TValue> : IViewableLookup<TKey, TValue> where TKey : notnull {

  int ILookup<TKey, TValue>.Count => _storage.Count;
  IEnumerable<TValue> ILookup<TKey, TValue>.this[TKey key] => _storage[key];
  IViewableSource<TValue> IViewableLookup<TKey, TValue>.this[TKey key] => _storage.TryGetValue(key, out IViewableGrouping<TKey, TValue>? value) ? value : EmptyViewableSource<TValue>.Instance;

  private readonly Dictionary<TKey, IViewableGrouping<TKey, TValue>> _storage = new();
  private readonly Signal<GroupingEvent<TKey, TValue>> _change = new();

  public IEnumerator<IGrouping<TKey, TValue>> GetEnumerator() {
    return new Enumerator(_storage.GetEnumerator());
  }

  IEnumerator IEnumerable.GetEnumerator() {
    return GetEnumerator();
  }

  public bool Contains(TKey key) {
    return _storage.ContainsKey(key);
  }

  public void Advise(Lifetime lifetime, Action<GroupingEvent<TKey, TValue>> handler) {
    foreach (IViewableGrouping<TKey, TValue> value in _storage.Values) {
      try {
        handler(GroupingEvent<TKey, TValue>.Add(value));
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    }

    _change.Advise(lifetime, handler);
  }

  public void View(Lifetime lifetime, Action<Lifetime, IViewableGrouping<TKey, TValue>> handler) {
    var lifetimes = new Dictionary<TKey, LifetimeDefinition>();

    Advise(lifetime, groupingEvent => {
      switch (groupingEvent.Kind) {
        case AddRemove.Add: {
          LifetimeDefinition def = Lifetime.Define(lifetime);
          lifetimes.Add(groupingEvent.Group.Key, def);
          handler(def.Lifetime, groupingEvent.Group);
          break;
        }
        case AddRemove.Remove: {
          LifetimeDefinition def = lifetimes[groupingEvent.Group.Key];
          lifetimes.Remove(groupingEvent.Group.Key);
          def.Terminate();
          break;
        }
        default:
          throw new ArgumentOutOfRangeException();
      }
    });
  }

  internal void Add(IViewableGrouping<TKey, TValue> grouping) {
    _storage.Add(grouping.Key, grouping);
    _change.Fire(GroupingEvent<TKey, TValue>.Add(grouping));
  }

  internal void Remove(IViewableGrouping<TKey, TValue> grouping) {
    _storage.Remove(grouping.Key);
    _change.Fire(GroupingEvent<TKey, TValue>.Remove(grouping));
  }

  private struct Enumerator : IEnumerator<IGrouping<TKey, TValue>> {

    public IGrouping<TKey, TValue> Current => _inner.Current.Value;
    object IEnumerator.Current => Current;

    private Dictionary<TKey, IViewableGrouping<TKey, TValue>>.Enumerator _inner;

    internal Enumerator(Dictionary<TKey, IViewableGrouping<TKey, TValue>>.Enumerator inner) {
      _inner = inner;
    }

    bool IEnumerator.MoveNext() {
      return _inner.MoveNext();
    }

    void IEnumerator.Reset() { }

    void IDisposable.Dispose() {
      _inner.Dispose();
    }

  }

}
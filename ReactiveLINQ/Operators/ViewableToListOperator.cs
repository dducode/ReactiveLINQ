using System.Collections;
using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive;

internal sealed class ViewableToListOperator<T> : IReadonlyViewableList<T> where T : notnull {

  public int Count => _storage.Count;
  public T this[int index] => _storage[index].value;

  private readonly List<(uint id, T value)> _storage = [];
  private readonly Signal<ListEvent<T>> _change = new();

  private uint _order;

  public ViewableToListOperator(IViewableSource<T> source, Lifetime lifetime) {
    if (lifetime.IsNotAlive)
      return;

    source.View(lifetime, (lx, x) => {
      lx.ThrowIfNotAlive();

      (uint Id, T Value) value = (++_order, x);
      int index = _storage.Count;
      _storage.Add(value);
      _change.Fire(ListEvent<T>.Add(index, value.Value));

      lx.OnTermination(() => {
        index = _storage.IndexOf(value);
        _storage.RemoveAt(index);
        _change.Fire(ListEvent<T>.Remove(index, value.Value));
      });
    });
  }

  public IEnumerator<T> GetEnumerator() {
    return _storage.Select(x => x.value).GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() {
    return GetEnumerator();
  }

  void ISource<ListEvent<T>>.Advise(Lifetime lifetime, Action<ListEvent<T>> handler) {
    for (var i = 0; i < _storage.Count; i++) {
      (_, T value) = _storage[i];
      try {
        handler(ListEvent<T>.Add(i, value));
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    }

    _change.Advise(lifetime, handler);
  }

  void IViewableSource<T>.View(Lifetime lifetime, Action<Lifetime, T> handler) {
    var lifetimes = new List<LifetimeDefinition>();

    this.AdviseAddRemove(lifetime, (kind, i, x) => {
      switch (kind) {
        case AddRemove.Add: {
          LifetimeDefinition def = Lifetime.Define(lifetime);
          lifetimes.Insert(i, def);
          handler(def.Lifetime, x);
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
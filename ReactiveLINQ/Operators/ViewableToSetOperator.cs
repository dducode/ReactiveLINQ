using System.Collections;
using JetBrains.Collections.Viewable;
using JetBrains.Diagnostics;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive;

internal sealed class ViewableToSetOperator<T> : IReadonlyViewableSet<T> where T : notnull {

  public int Count => _storage.Count;

  private readonly HashSet<T> _storage;
  private readonly Signal<SetEvent<T>> _change = new();

  public ViewableToSetOperator(IViewableSource<T> source, Lifetime lifetime, IEqualityComparer<T> comparer) {
    _storage = new HashSet<T>(comparer);
    if (lifetime.IsNotAlive)
      return;

    source.Distinct(comparer).View(lifetime, (lx, x) => {
      lx.Bracket(() => {
        _storage.Add(x);
        _change.Fire(SetEvent<T>.Add(x));
      }, () => {
        _storage.Remove(x);
        _change.Fire(SetEvent<T>.Remove(x));
      });
    });
  }

  public bool Contains(T value) {
    return _storage.Contains(value);
  }

  public IEnumerator<T> GetEnumerator() {
    return _storage.GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() {
    return GetEnumerator();
  }

  void ISource<SetEvent<T>>.Advise(Lifetime lifetime, Action<SetEvent<T>> handler) {
    foreach (T value in _storage) {
      try {
        handler(SetEvent<T>.Add(value));
      }
      catch (Exception e) {
        Log.Root.Error(e);
      }
    }

    _change.Advise(lifetime, handler);
  }

  void IViewableSource<T>.View(Lifetime lifetime, Action<Lifetime, T> handler) {
    var lifetimes = new Dictionary<T, LifetimeDefinition>();

    ((ISource<SetEvent<T>>)this).Advise(lifetime, setEvent => {
      switch (setEvent.Kind) {
        case AddRemove.Add: {
          LifetimeDefinition def = Lifetime.Define(lifetime);
          lifetimes.Add(setEvent.Value, def);
          handler(def.Lifetime, setEvent.Value);
          break;
        }

        case AddRemove.Remove: {
          LifetimeDefinition def = lifetimes[setEvent.Value];
          lifetimes.Remove(setEvent.Value);
          def.Terminate();
          break;
        }
        default:
          throw new ArgumentOutOfRangeException();
      }
    });
  }

}
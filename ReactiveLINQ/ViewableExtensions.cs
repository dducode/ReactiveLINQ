using System.Diagnostics.Contracts;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;
using Linq.Reactive.Collections;

namespace Linq.Reactive;

public static class ViewableExtensions {

  public static IViewableSource<T> AsViewable<T>(this IViewableList<T> source) where T : notnull {
    return new ListToViewableOperator<T>(source);
  }

  public static IViewableSource<T> AsViewable<T>(this IViewableSet<T> source) where T : notnull {
    return new SetToViewableOperator<T>(source);
  }

  public static IViewableSource<T> AsViewable<T>(this IReadonlyProperty<T> property) {
    return new PropertyToViewableOperator<T>(property);
  }

  [Pure]
  public static IReadonlyProperty<T> ToViewableProperty<T>(this IViewableSource<T> source, Lifetime lifetime) {
    return new ViewableToPropertyOperator<T>(source, lifetime);
  }

  [Pure]
  public static IReadonlyViewableList<T> ToViewableList<T>(this IViewableSource<T> source, Lifetime lifetime) where T : notnull {
    return new ViewableToListOperator<T>(source, lifetime);
  }

  [Pure]
  public static IReadonlyViewableSet<T> ToViewableSet<T>(this IViewableSource<T> source, Lifetime lifetime, IEqualityComparer<T>? comparer = null) where T : notnull {
    return new ViewableToSetOperator<T>(source, lifetime, comparer ?? EqualityComparer<T>.Default);
  }

}
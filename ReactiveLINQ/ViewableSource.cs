using System.Diagnostics.Contracts;

namespace Linq.Reactive;

/// <summary>Provides factory methods for viewable sources.</summary>
public static class ViewableSource {

  /// <summary>Returns a viewable source that always has zero elements.</summary>
  /// <typeparam name="T">The type of the elements.</typeparam>
  /// <returns>The shared empty viewable source for <typeparamref name="T"/>.</returns>
  [Pure]
  public static IViewableSource<T> Empty<T>() {
    return EmptyViewableSource<T>.Instance;
  }

}
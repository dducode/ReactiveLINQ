namespace Linq.Reactive;

public static class ViewableSource {

  public static IViewableSource<T> Empty<T>() {
    return EmptyViewableSource<T>.Instance;
  }

}
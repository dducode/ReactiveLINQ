using JetBrains.Annotations;
using JetBrains.Collections.Viewable;
using JetBrains.Lifetimes;

namespace Linq.Reactive.Tests;

[TestSubject(typeof(JoinSource<,,,>))]
public class JoinSourceTests {

  [Fact]
  public void ChangeSourceListsTest() {
    using LifetimeDefinition def = Lifetime.Define();
    var users = new ViewableList<User> { new("1", "Tom"), new("2", "Bob") };
    var orders = new ViewableList<Order> { new("1", "Samsung"), new("4", "Huawei") };
    var result = users.AsViewable()
      .Join(orders.AsViewable(), user => user.Id, order => order.UserId, (user, order) => new { userName = user.Name, orderName = order.Name })
      .ToViewableList(def.Lifetime);

    Assert.Equal([new { userName = "Tom", orderName = "Samsung" }], result);

    users.Add(new User("4", "Sam"));
    Assert.Equal([
      new { userName = "Tom", orderName = "Samsung" },
      new { userName = "Sam", orderName = "Huawei" }
    ], result);

    users.Remove(users.First(user => user.Name == "Bob"));
    Assert.Equal([
      new { userName = "Tom", orderName = "Samsung" },
      new { userName = "Sam", orderName = "Huawei" }
    ], result);

    orders.Add(new Order("1", "Apple"));
    Assert.Equal([
      new { userName = "Tom", orderName = "Samsung" },
      new { userName = "Sam", orderName = "Huawei" },
      new { userName = "Tom", orderName = "Apple" }
    ], result);

    orders.Remove(orders.First(order => order.Name == "Samsung"));
    Assert.Equal([
      new { userName = "Sam", orderName = "Huawei" },
      new { userName = "Tom", orderName = "Apple" }
    ], result);
  }

}

file class User(string id, string name) {

  public string Id { get; } = id;
  public string Name { get; } = name;

}

file class Order(string userId, string name) {

  public string UserId { get; } = userId;
  public string Name { get; } = name;

}
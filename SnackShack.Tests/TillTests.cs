namespace SnackShack.Tests;

[TestClass]
public class TillTests
{
    private static readonly Snack Chips = new Snack("Chips", "Salty", 1.50m, 160);
    private static readonly Snack Cookie = new Snack("Cookie", "Sweet", 1.25m, 210);

    [TestMethod]
    public void Ring_ThreeChipsOnMonday_AddsThatSaleToSales()
    {
        Till till = new Till();

        till.Ring(Chips, 3, "Mon");

        Assert.AreEqual(1, till.Sales.Count);
        Assert.AreSame(Chips, till.Sales[0].Snack);
        Assert.AreEqual(3, till.Sales[0].Quantity);
        Assert.AreEqual("Mon", till.Sales[0].Day);
    }

    [TestMethod]
    public void Ring_OneSubscriber_HearsTheSaleThatWasAdded()
    {
        Till till = new Till();
        List<Sale> heard = new List<Sale>();
        till.SaleRung += (sender, e) => heard.Add(e.Sale);

        till.Ring(Cookie, 2, "Tue");

        Assert.AreEqual(1, heard.Count);
        Assert.AreSame(till.Sales[0], heard[0]);
    }

    [TestMethod]
    public void Ring_TheSender_IsTheTillItself()
    {
        Till till = new Till();
        object? sender = null;
        till.SaleRung += (s, e) => sender = s;

        till.Ring(Chips, 1, "Wed");

        Assert.AreSame(till, sender);
    }

    [TestMethod]
    public void Ring_TwoSubscribersTwoSales_EachHearsBothInOrder()
    {
        Till till = new Till();
        List<string> heard = new List<string>();
        till.SaleRung += (sender, e) => heard.Add($"screen {e.Sale.Snack.Name} x{e.Sale.Quantity}");
        till.SaleRung += (sender, e) => heard.Add($"log {e.Sale.Snack.Name} x{e.Sale.Quantity}");

        till.Ring(Chips, 3, "Thu");
        till.Ring(Cookie, 1, "Thu");

        CollectionAssert.AreEqual(
            new List<string> { "screen Chips x3", "log Chips x3", "screen Cookie x1", "log Cookie x1" },
            heard);
    }

    [TestMethod]
    public void Ring_NoSubscribers_StillAddsTheSaleWithoutThrowing()
    {
        Till till = new Till();

        till.Ring(Cookie, 4, "Fri");

        Assert.AreEqual(1, till.Sales.Count);
        Assert.AreEqual(4, till.Sales[0].Quantity);
    }
}

namespace SnackShack;

// The counter's till. Each time a sale is rung up, it keeps the sale and tells every subscriber, such as the screen
// and the log, without knowing who they are. The SaleRung event and SaleEventArgs are ready; write Ring.
//
// Requirements:
// - Ring(snack, quantity, day): make a Sale from the three values, add it to Sales, and then raise SaleRung, with
//   this till as the sender and a SaleEventArgs holding the new sale.
// - Every subscriber hears every sale, in the order they subscribed.
// - With no subscribers, Ring still adds the sale to Sales, and doesn't throw.
public class Till
{
    public event EventHandler<SaleEventArgs>? SaleRung;

    public List<Sale> Sales { get; } = new List<Sale>();

    public void Ring(Snack snack, int quantity, string day)
    {
    }
}

// The data a SaleRung handler gets: the sale that was just rung up. It's finished.
public class SaleEventArgs : EventArgs
{
    public Sale Sale { get; }

    public SaleEventArgs(Sale sale)
    {
        Sale = sale;
    }
}

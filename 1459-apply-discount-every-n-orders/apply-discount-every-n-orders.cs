public class Cashier
{
    int n;
    int counter;
    int discount;
    Dictionary<int, int> price = new();

    public Cashier(int n, int discount, int[] products, int[] prices)
    {
        this.n = n;
        this.discount = discount;
        this.price = products.Zip(prices).ToDictionary();
    }

    public double GetBill(int[] product, int[] amount)
    {
        var bill = 0d;

        foreach (var (id, quantity) in product.Zip(amount))
            bill += quantity * price[id];

        if (++counter % n == 0)
            bill *= (100d - discount) / 100d;

        return bill;
    }
}
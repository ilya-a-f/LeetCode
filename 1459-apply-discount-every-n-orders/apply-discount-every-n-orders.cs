public class Cashier
{
    long counter;
    int n, discount;
    Dictionary<int, int> price;

    public Cashier(int n, int discount, int[] products, int[] prices)
    {
        this.n = n;
        this.discount = discount;
        this.price = products.Zip(prices).ToDictionary();
    }

    public double GetBill(int[] product, int[] amount)
    {
        var bill = 0d;

        System.Threading.Interlocked.Increment(ref counter);

        for (var i = 0; i < product.Length; i++)
            bill += 1d * amount[i] * price[product[i]];

        if (counter % n == 0)
            bill *= (100d - discount) / 100d;

        return bill;
    }
}
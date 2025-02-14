public class ProductOfNumbers
{
    List<int> products = new();

    public void Add(int num)
    {
        if (num == 0)
            products.Clear();
        else
            products.Add(products.LastOrDefault(1) * num);
    }

    public int GetProduct(int k)
    {
        return (products.Count - k) switch
        {
            < 0 => 0,
            0 => products[^1],
            var i => products[^1] / products[i - 1],
        };
    }
}
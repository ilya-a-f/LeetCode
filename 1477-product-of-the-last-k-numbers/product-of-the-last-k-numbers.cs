public class ProductOfNumbers
{
    List<int> products = new([1]);

    public ProductOfNumbers() { }
    
    public void Add(int num)
    {
        if (num == 0)
        {
            products.Clear();
            products.Add(1);
        }
        else
            products.Add(num * products[^1]);
    }
    
    public int GetProduct(int k)
    {
        if (products.Count <= k)
            return 0;
        else
            return products[^1] / products[^(k + 1)];
    }
}
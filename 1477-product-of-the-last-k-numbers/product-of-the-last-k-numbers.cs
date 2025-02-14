public class ProductOfNumbers
{
    List<int> products = new();
    int lastZero = -1;

    public ProductOfNumbers() { }
    
    public void Add(int num)
    {
        //Console.WriteLine("\nAdd " + num);
        if (num == 0)
        {
            lastZero = products.Count;
            num = 1;
        }
        else if (products.Count > 0)
            num *= products[^1];
        
        products.Add(num);
        

        //Console.WriteLine($"{string.Join(",", products)} lastZero=" + lastZero);
    }
    
    public int GetProduct(int k)
    {
        //Console.WriteLine("\nget " + k);
        //Console.WriteLine($"{string.Join(",", products)} lastZero={lastZero}");

        if (products.Count - k <= lastZero)
            return 0;

        var res = products[^1];
        if (k < products.Count)
            res /= products[^(k + 1)];

        //Console.WriteLine("res="+res);
        return res;
    }
}
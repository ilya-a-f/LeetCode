public class Solution
{
    public int IntegerBreak(int n)
    {
        var result = 0;
        var cache = new Dictionary<int, int>();

        for (var i = 1; i < n; i++)
            result = Math.Max(result, i * MaxProduct(n - i));

        return result;

        int MaxProduct(int n)
        {
            if (cache.TryGetValue(n, out var maxProduct))
                return maxProduct;
            else
                maxProduct = n;

            for (var i = 1; i < n; i++)
            {
                var product = i * MaxProduct(n - i);
                maxProduct = Math.Max(product, maxProduct);
            }

            return cache[n] = maxProduct;
        }
    }
}
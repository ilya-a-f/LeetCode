public class Solution
{
    public int TupleSameProduct(int[] nums)
    {
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        for (var j = 0; j < nums.Length; j++)
        {
            if (i != j)
            {
                var product = nums[i] * nums[j];
                dict.TryAdd(product, 0);
                dict[product] += 1;
            }
        }

        var result = 0;

        foreach (var (product, count) in dict)
            result += count * (count / 2 - 1) * 2;

        return result;                
    }
}
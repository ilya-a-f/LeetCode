public class Solution
{
    public int TupleSameProduct(int[] nums)
    {
        var result = 0;
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length - 1; i++)
        for (var j = i + 1; j < nums.Length; j++)
        {
            var product = nums[i] * nums[j];
            dict.TryAdd(product, 0);
            result += dict[product];
            dict[product] += 1;
        }

        return result * 8;
    }
}
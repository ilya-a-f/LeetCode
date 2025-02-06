public class Solution
{
    public int TupleSameProduct(int[] nums)
    {
        var result = 0;
        var capacity = nums.Length * nums.Length;
        var dict = new Dictionary<int, int>(capacity);

        for (var i = 0; i < nums.Length - 1; i++)
        for (var j = i + 1; j < nums.Length; j++)
        {
            var product = nums[i] * nums[j];

            if (dict.TryGetValue(product, out var count))
                result += count;

            dict[product] = count + 1;
        }

        return result * 8;
    }
}
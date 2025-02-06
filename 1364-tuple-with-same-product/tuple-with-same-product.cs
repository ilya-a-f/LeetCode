public class Solution
{
    public int TupleSameProduct(int[] nums)
    {
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length - 1; i++)
        for (var j = i + 1; j < nums.Length; j++)
        {
            var product = nums[i] * nums[j];
            dict[product] = dict.GetValueOrDefault(product) + 1;
        }

        return dict.Values.Sum(count => count * (count - 1) * 4);
    }
}
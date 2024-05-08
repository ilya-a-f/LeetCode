public class Solution
{
    public int UnequalTriplets(int[] nums)
    {
        var left = 0;
        var right = nums.Length;
        var result = 0;
        var counter = nums.GroupBy(num => num);

        foreach (var values in counter)
        {
            var count = values.Count();
            right -= count;
            result += left * count * right;
            left += count;
        }

        return result;
    }
}
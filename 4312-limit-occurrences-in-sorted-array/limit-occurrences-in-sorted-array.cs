public class Solution
{
    public int[] LimitOccurrences(int[] nums, int k)
    {
        var result = new List<int>();
        var counter = 0;

        foreach (var num in nums)
        {
            var prev = result.Count == 0 ? int.MinValue : result[^1];
            counter = (num == prev) ? counter + 1 : 1;
            if (counter <= k)
                result.Add(num);
        }

        return result.ToArray();
    }
}
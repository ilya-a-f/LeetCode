public class Solution
{
    public int FindLHS(int[] nums)
    {
        var result = 0;
        var counter = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            counter[num] = counter.GetValueOrDefault(num) + 1;

            if (counter.ContainsKey(num - 1))
                result = Math.Max(result, counter[num] + counter[num - 1]);

            if (counter.ContainsKey(num + 1))
                result = Math.Max(result, counter[num] + counter[num + 1]);
        }

        return result;
    }
}
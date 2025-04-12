public class Solution
{
    public int MinimumSumSubarray(IList<int> nums, int l, int r)
    {
        var result = int.MaxValue;
        var prefix = new List<int>([0]);
        foreach (var num in nums)
            prefix.Add(num + prefix[^1]);

        //Console.WriteLine(string.Join(',', prefix));

        for (var i = 0; i < prefix.Count; i++)
        for (var len = l; len <= r && i + len < prefix.Count; len++)
        {
            var sum = prefix[i + len] - prefix[i];

            //Console.WriteLine($"i={i} j={i + len} sum={sum}");

            if (result > sum && sum > 0)
                result = sum;
        }

        return result != int.MaxValue ? result : -1;
    }
}
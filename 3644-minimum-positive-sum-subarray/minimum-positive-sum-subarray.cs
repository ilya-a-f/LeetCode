public class Solution
{
    public int MinimumSumSubarray(IList<int> nums, int l, int r)
    {
        var result = int.MaxValue;
        var prefix = new List<int>([0]);
        foreach (var num in nums)
            prefix.Add(num + prefix[^1]);

        Console.WriteLine(string.Join(',', prefix));


        for (var i = 0; i < prefix.Count; i++)
        for (var j = i + l; j < Math.Min(i + r + 1, prefix.Count); j++)
        {
            
            var sum = prefix[j] - prefix[i];

            Console.WriteLine($"i={i} j={j} sum={sum}");

            if (result > sum && sum > 0)
                result = sum;
        }

        return result != int.MaxValue ? result : -1;
    }
}
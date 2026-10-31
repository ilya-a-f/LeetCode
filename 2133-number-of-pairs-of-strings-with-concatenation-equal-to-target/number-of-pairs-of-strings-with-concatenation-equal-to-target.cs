using static System.StringComparison;

public class Solution
{
    public int NumOfPairs(string[] nums, string target)
    {
        var result = 0;
        var prefixCount = new int[target.Length + 1];
        var suffixCount = new int[target.Length + 1];

        foreach (var num in nums)
        {
            if (target.EndsWith(num, Ordinal))
                result += prefixCount[target.Length - num.Length];

            if (target.StartsWith(num, Ordinal))
                result += suffixCount[target.Length - num.Length];

            if (target.EndsWith(num, Ordinal))
                suffixCount[num.Length] += 1;

            if (target.StartsWith(num, Ordinal))
                prefixCount[num.Length] += 1;
        }

        return result;
    }
}
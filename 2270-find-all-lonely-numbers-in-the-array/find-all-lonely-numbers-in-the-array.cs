public class Solution
{
    public IList<int> FindLonely(int[] nums)
    {
        var result = new List<int>();
        var freq = nums.CountBy(num => num).ToDictionary();

        foreach (var (num, count) in freq)
        {
            if (count != 1)
                continue;

            if (!freq.ContainsKey(num + 1) &&
                !freq.ContainsKey(num - 1))
                result.Add(num);
        }

        return result;
    }
}
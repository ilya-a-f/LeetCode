public class Solution
{
    public IList<IList<int>> FindMatrix(int[] nums)
    {
        var dict = new Dictionary<int, int>();
        var result = new List<IList<int>>();

        foreach (var num in nums)
        {
            dict.TryAdd(num, 0);

            if (++dict[num] > result.Count)
                result.Add(new List<int>());

            result[dict[num] - 1].Add(num);
        }

        return result;
    }
}
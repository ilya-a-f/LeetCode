public class Solution
{
    public IList<IList<int>> FindMatrix(int[] nums)
    {
        Span<int> dict = stackalloc int[nums.Length + 1];
        var result = new List<IList<int>>();

        foreach (var num in nums)
        {
            if (++dict[num] > result.Count)
                result.Add(new List<int>());

            result[dict[num] - 1].Add(num);
        }

        return result;
    }
}
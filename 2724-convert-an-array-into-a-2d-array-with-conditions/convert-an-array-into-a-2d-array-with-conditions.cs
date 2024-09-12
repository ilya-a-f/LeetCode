public class Solution
{
    public IList<IList<int>> FindMatrix(int[] nums)
    {
        var freq = new int[nums.Length + 1];
        var result = new List<IList<int>>();

        foreach (var num in nums)
        {
            if (++freq[num] > result.Count)
                result.Add(new List<int>());

            result[freq[num] - 1].Add(num);
        }

        return result;
    }
}
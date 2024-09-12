public class Solution
{
    public IList<IList<int>> FindMatrix(int[] nums)
    {
        var dict = new Dictionary<int, int>();
        var result = new List<IList<int>>();

        foreach (var num in nums)
        {
            dict.TryAdd(num, 0);
            var row = dict[num] += 1;

            if (result.Count < row)
                result.Add(new List<int>());

            result[row - 1].Add(num);
        }

        return result;
    }
}
public class Solution
{
    public IList<IList<int>> FindMatrix(int[] nums)
    {
        var dict = new Dictionary<int, int>();
        var result = new List<IList<int>>();
        
        foreach (var num in nums)
        {
            if (dict.TryGetValue(num, out var row))
                row = dict[num] += 1;
            else
                row = dict[num] = 0;

            if (result.Count == row)
                result.Add(new List<int>());
            
            result[row].Add(num);
        }

        return result;
    }
}
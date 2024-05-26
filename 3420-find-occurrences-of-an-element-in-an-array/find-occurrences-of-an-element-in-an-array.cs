public class Solution
{
    public int[] OccurrencesOfElement(int[] nums, int[] queries, int x)
    {
        var indexes = new List<int>();

        for (var i = 0; i < nums.Length; i++)
            if (nums[i] == x)
                indexes.Add(i);

        return Array.ConvertAll(queries, q => q <= indexes.Count ? indexes[q - 1] : -1);
    }
}
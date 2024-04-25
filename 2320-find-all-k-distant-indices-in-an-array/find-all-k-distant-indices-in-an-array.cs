public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var distL = 100_000;
        var distR = 100_000;

        var result = new List<int>();

        for (int i = 0, j = nums.Length - 1; i < nums.Length; i++, j--)
        {
            distL = (nums[i] == key) ? 0 : distL + 1;
            distR = (nums[j] == key) ? 0 : distR + 1;

            if (distL <= k)
                result.Add(i);

            if (distR <= k)
                result.Add(j);
        }

        return result.Distinct().Order().ToList();
    }
}
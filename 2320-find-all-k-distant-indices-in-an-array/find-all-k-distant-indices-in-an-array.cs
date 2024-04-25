public class Solution
{
    const int MaxDistance = 1_000_000;

    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var distL = MaxDistance;
        var distR = MaxDistance;
        var result = new List<int>();

        for (var i = 0; i < nums.Length; i++)
        {
            var j = nums.Length - i - 1;

            distL = (nums[i] == key) ? 0 : distL + 1;
            distR = (nums[j] == key) ? 0 : distR + 1;

            if (distL <= k) result.Add(i);
            if (distR <= k) result.Add(j);
        }

        return result.Distinct().Order().ToList();
    }
}
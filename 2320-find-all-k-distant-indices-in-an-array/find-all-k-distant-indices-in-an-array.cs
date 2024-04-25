public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        int? distL = null;
        int? distR = null;
        var result = new List<int>();

        for (var l = 0; l < nums.Length; l++)
        {
            var r = nums.Length - l - 1;

            distL = nums[l] == key ? 0 : distL + 1;
            distR = nums[r] == key ? 0 : distR + 1;

            if (distL <= k) result.Add(l);
            if (distR <= k) result.Add(r);
        }

        return result.Distinct().Order().ToList();
    }
}
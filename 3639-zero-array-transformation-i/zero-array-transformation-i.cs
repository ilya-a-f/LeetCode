public class Solution
{
    public bool IsZeroArray(int[] nums, int[][] queries)
    {
        var update = new int[nums.Length + 1];

        foreach (var q in queries)
        {
            update[q[0]] += 1;
            update[q[1] + 1] -= 1;
        }

        for (var i = 1; i <= nums.Length; i++)
            update[i] += update[i - 1];

        for (var i = 0; i < nums.Length; i++)
            if (update[i] < nums[i])
                return false;

        return true;
    }
}
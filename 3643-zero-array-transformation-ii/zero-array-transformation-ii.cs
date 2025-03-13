public class Solution
{
    public int MinZeroArray(int[] nums, int[][] queries)
    {
        var left = 0;
        var right = queries.Length;
        var update = new int[nums.Length + 1];

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckZeroArray(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left <= queries.Length ? left : -1;

        bool CheckZeroArray(int k)
        {
            Array.Clear(update);

            for (var i = 0; i < k; i++)
            {
                var l = queries[i][0];
                var r = queries[i][1] + 1;
                update[l] += queries[i][2];
                update[r] -= queries[i][2];
            }

            for (var i = 1; i <= nums.Length; i++)
                update[i] += update[i - 1];

            for (var i = 0; i < nums.Length; i++)
                if (nums[i] > update[i])
                    return false;

            return true;
        }
    }
}
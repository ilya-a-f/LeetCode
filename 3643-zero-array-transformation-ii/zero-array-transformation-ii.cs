public class Solution
{
    public int MinZeroArray(int[] nums, int[][] queries)
    {
        var left = 0;
        var right = queries.Length;
        var diff = new int[nums.Length + 1];

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckZeroArray(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left > queries.Length ? -1 : left;

        //var diff = new int[nums.Length + 1];
        //Console.WriteLine(CheckZeroArray(2));
        //return -1;

        bool CheckZeroArray(int k)
        {
            Array.Clear(diff);

            for (var i = 0; i < k; i++)
            {
                var l = queries[i][0];
                var r = queries[i][1];
                var v = queries[i][2];
                diff[l] += v;
                diff[r + 1] -= v;
            }

            //Console.WriteLine(string.Join(',', diff));

            for (var j = 1; j <= nums.Length; j++)
            {
                diff[j] += diff[j - 1];
            }

            //Console.WriteLine(string.Join(',', diff));

            for (var j = 0; j < nums.Length; j++)
            {
                if (nums[j] - diff[j] > 0)
                    return false;
            }

            return true;
        }
    }
}
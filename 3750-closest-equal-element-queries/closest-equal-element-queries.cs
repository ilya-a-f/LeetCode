using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public IList<int> SolveQueries(int[] nums, int[] queries)
    {
        var answer = new int[queries.Length];
        var distances = new int[nums.Length];
        Array.Fill(distances, nums.Length);

        CalcDistances(step: +1);
        CalcDistances(step: -1);

        for (var i = 0; i < queries.Length; i++)
        {
            var index = queries[i];
            var distance = distances[index];

            if (distance != nums.Length)
                answer[i] = distance;
            else
                answer[i] = -1;
        }

        return answer;

        void CalcDistances(int step)
        {
            var left = 0;
            var right = 0;
            var n = nums.Length;

            var leftDict = new Dictionary<int, int>(n);
            var rightDict = new Dictionary<int, int>(n);

            for (var i = 0; i < 2 * n; i++)
            {
                ref var prevLeft = ref GetValueRefOrAddDefault(
                    leftDict, nums[left], out var leftExists);

                if (distances[left] > i - prevLeft && leftExists)
                    distances[left] = i - prevLeft;

                ref var prevRight = ref GetValueRefOrAddDefault(
                    rightDict, nums[right], out var rightExists);

                if (distances[right] > i - prevRight && rightExists)
                    distances[right] = i - prevRight;

                prevLeft = prevRight = i;

                left = (left + n + 1) % n;
                right = (right + n - 1) % n;
            }
        }
    }
}
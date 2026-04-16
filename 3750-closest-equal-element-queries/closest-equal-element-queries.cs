using System.Runtime.InteropServices;

public class Solution
{
    public IList<int> SolveQueries(int[] nums, int[] queries)
    {
        var answer = new int[queries.Length];
        
        var leftDistances = GetDistances(+1);
        var rightDistances = GetDistances(-1);

        for (var i = 0; i < queries.Length; i++)
        {
            var left = leftDistances[queries[i]];
            var right = rightDistances[queries[i]];
            var distance = Math.Min(left, right);

            if (distance != nums.Length)
                answer[i] = distance;
            else
                answer[i] = -1;
        }

        return answer;

        int[] GetDistances(int step)
        {
            //dict.Clear();
            var dict = new Dictionary<int, int>();

            var index = 0;
            var n = nums.Length;
            var distances = new int[n];

            for (var i = 0; i < 2 * n; i++)
            {
                ref var prev = ref CollectionsMarshal.GetValueRefOrAddDefault(
                    dict, nums[index], out var exists);

                if (exists)
                    distances[index] = i - prev;

                prev = i;
                index += n + step;
                index %= n;
            }

            return distances;
        }
    }
}
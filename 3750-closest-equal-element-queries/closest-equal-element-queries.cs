using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public IList<int> SolveQueries(int[] nums, int[] queries)
    {
        var dict = new Dictionary<int, int>();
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
            dict.Clear();

            var index = 0;
            var n = nums.Length;

            for (var i = 0; i < 2 * n; i++)
            {
                ref var prev = ref GetValueRefOrAddDefault(
                    dict, nums[index], out var exists);

                if (exists && distances[index] > i - prev)
                    distances[index] = i - prev;

                prev = i;

                index += n + step;
                index %= n;
            }
        }
    }
}
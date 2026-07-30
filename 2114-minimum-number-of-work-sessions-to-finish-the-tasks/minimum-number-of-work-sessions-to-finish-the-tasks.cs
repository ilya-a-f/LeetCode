public class Solution
{
    public int MinSessions(int[] tasks, int sessionTime)
    {
        var cache = new Dictionary<(int, int), int>();
        return Search(finished: 0, leftTime: 0);

        int Search(int finished, int leftTime)
        {
            if (int.PopCount(finished) == tasks.Length)
                return 0;

            var key = (finished, leftTime);
            if (cache.TryGetValue(key, out var result))
                return result;

            result = tasks.Length - int.PopCount(finished);

            for (var i = 0; i < tasks.Length; i++)
            {
                var nextFinished = finished | 1 << i;
                if ((finished & 1 << i) != 0)
                    continue;

                if (leftTime - tasks[i] >= 0)
                {
                    var next = Search(nextFinished, leftTime - tasks[i]);
                    result = Math.Min(result, next);
                }
                else
                {
                    var next = Search(nextFinished, sessionTime - tasks[i]);
                    result = Math.Min(result, next + 1);
                }
            }

            return cache[key] = result;
        }
    }
}
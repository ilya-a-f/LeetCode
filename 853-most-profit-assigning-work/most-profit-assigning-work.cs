public class Solution
{
    public record Job(int difficulty, int profit)
    {
        public int maxProfit { get; set; }
    };

    public int MaxProfitAssignment(int[] difficulty, int[] profit, int[] worker)
    {
        var jobs = Enumerable.Range(0, difficulty.Length)
            .Select(i => new Job(difficulty[i], profit[i]))
            .OrderBy(j => j.difficulty)
            .ThenByDescending(j => j.profit)
            .ToArray();

        var maxProfit = int.MinValue;
        foreach (var job in jobs)
        {
            maxProfit = Math.Max(maxProfit, job.profit);
            job.maxProfit = maxProfit;
        }

        //Console.WriteLine(string.Join("\n", jobs.Select(j => j.ToString())));

        return worker.Sum(w =>
        {
            var index = jobs.BinarySearch(job => job.difficulty > w);
            var maxProfit = index == 0 ? 0 : jobs[index - 1].maxProfit;
            //Console.WriteLine($"w={w} index={index} mp={maxProfit}");
            return maxProfit;
        });
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(this IList<T> list, Predicate<T> predicate)
    {
        var left = 0;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(list[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}

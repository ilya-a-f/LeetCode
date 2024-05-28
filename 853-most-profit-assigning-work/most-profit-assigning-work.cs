public class Solution
{
    public record struct Job(int Difficulty, int Profit)
    {
        public int MaxProfit { get; set; }
    };

    public int MaxProfitAssignment(int[] difficulty, int[] profit, int[] worker)
    {
        var jobs = Enumerable.Range(0, difficulty.Length)
            .Select(i => new Job(difficulty[i], profit[i]))
            .OrderBy(j => j.Difficulty)
            .ThenByDescending(j => j.Profit)
            .ToArray();

        var maxProfit = int.MinValue;

        for (var i = 0; i < jobs.Length; i++)
        {
            maxProfit = Math.Max(maxProfit, jobs[i].Profit);
            jobs[i].MaxProfit = maxProfit;
        }

        return worker.Sum(skill =>
        {
            var index = jobs.BinarySearch(job => job.Difficulty > skill);
            return index == 0 ? 0 : jobs[index - 1].MaxProfit;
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

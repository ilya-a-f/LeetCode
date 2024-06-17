public class Solution
{
    public record struct Job(int Difficulty, int Profit);

    public int MaxProfitAssignment(int[] difficulty, int[] profit, int[] worker)
    {
        var max = int.MinValue;

        var jobs = difficulty
            .Zip(profit, (d, p) => new Job(d, p))
            .OrderBy(j => j.Difficulty)
            .ThenByDescending(j => j.Profit)
            .Select(j => j with { Profit = max = Math.Max(max, j.Profit) })
            .ToList();

        return worker.Sum(skill =>
        {
            var index = jobs.BinarySearch(job => job.Difficulty > skill);
            return jobs.ElementAtOrDefault(index - 1).Profit;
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

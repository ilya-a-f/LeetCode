public class Solution
{
    public int MaximumPopulation(int[][] logs)
    {
        var years = new SortedDictionary<int, int>();

        foreach (var log in logs)
        {
            var birth = log[0];
            var death = log[1];
            years.TryAdd(birth, 0);
            years.TryAdd(death, 0);
            years[birth] += 1;
            years[death] -= 1;
        }

        var result = 0;
        var curPop = 0;
        var maxPop = 0;

        foreach (var (year, delta) in years)
        {
            //Console.WriteLine($"year={year} pop={curPop}, delta={delta}");

            curPop += delta;
            if (curPop > maxPop)
            {
                maxPop = curPop;
                result = year;
            }
        }

        return result;
    }
}
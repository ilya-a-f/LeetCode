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

        var maxyear = 0;
        var current = 0;
        var maximum = 0;

        foreach (var (year, delta) in years)
        {
            current += delta;

            if (current > maximum)
            {
                maximum = current;
                maxyear = year;
            }
        }

        return maxyear;
    }
}
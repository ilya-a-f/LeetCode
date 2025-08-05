public class Solution
{
    public int EarliestFinishTime(int[] landStartTime, int[] landDuration, int[] waterStartTime, int[] waterDuration)
    {
        var option1 = Option(landStartTime, landDuration, waterStartTime, waterDuration);
        var option2 = Option(waterStartTime, waterDuration, landStartTime, landDuration);
        return Math.Min(option1, option2);
    }

    int Option(int[] firstStartTime, int[] firstDuration, int[] secondStartTime, int[] secondDuration)
    {
        var minFirstEnd = firstStartTime.Zip(firstDuration, (a, b) => a + b).Min();

        return secondStartTime.Zip(secondDuration)
            .Select(p => Math.Max(p.Item1, minFirstEnd) + p.Item2)
            .Min();
    }
}
public class Solution
{
    public int EarliestFinishTime(int[] landStartTime, int[] landDuration, int[] waterStartTime, int[] waterDuration)
    {
        var option1 = Option(landStartTime, landDuration, waterStartTime, waterDuration);
        var option2 = Option(waterStartTime, waterDuration, landStartTime, landDuration);
        return Math.Min(option1, option2);
    }

    public int Option(int[] firstStart, int[] firstDuration, int[] secondStart, int[] secondDuration)
    {
        var minFirstEnd = int.MaxValue;
        var minSecondEnd = int.MaxValue;

        for (var i = 0; i < firstStart.Length; i++)
        {
            var firstEnd = firstStart[i] + firstDuration[i];
            minFirstEnd = Math.Min(firstEnd, minFirstEnd);
        }

        for (var j = 0; j < secondStart.Length; j++)
        {
            var actualSecondStart = Math.Max(secondStart[j], minFirstEnd);
            var secondEnd = actualSecondStart + secondDuration[j];
            minSecondEnd = Math.Min(secondEnd, minSecondEnd);
        }

        return minSecondEnd;
    }
}
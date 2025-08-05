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
        var minFirstEnd = int.MaxValue;        
        for (var i = 0; i < firstStartTime.Length; i++)
        {
            var firstEnd = firstStartTime[i] + firstDuration[i];
            minFirstEnd = Math.Min(minFirstEnd, firstEnd);
        }

        var minSecondEnd = int.MaxValue;
        for (var j = 0; j < secondStartTime.Length; j++)
        {
            var secondStart = Math.Max(secondStartTime[j], minFirstEnd);
            var secondEnd = secondStart + secondDuration[j];
            minSecondEnd = Math.Min(minSecondEnd, secondEnd);
        }

        return minSecondEnd;
    }
}
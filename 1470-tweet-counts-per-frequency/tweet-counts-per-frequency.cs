public class TweetCounts
{
    private Dictionary<string, List<int>> dict = new();

    public void RecordTweet(string tweetName, int time)
    {
        if (!dict.TryGetValue(tweetName, out var times))
            dict[tweetName] = times = new();

        var index = times.FindIndex(time);
        times.Insert(index, time);
    }

    public IList<int> GetTweetCountsPerFrequency(
        string freq, string tweetName, int startTime, int endTime)
    {
        if (!dict.TryGetValue(tweetName, out var times))
            times = new();

        var result = new List<int>();
        var period = freq switch
        {
            "day" => 24 * 60 * 60,
            "hour" => 60 * 60,
            "minute" => 60,
        };

        var startIndex = times.FindIndex(startTime);

        for (var time = startTime; time <= endTime; time += period)
        {
            var endOfPeriod = Math.Min(time + period, endTime + 1);
            var endIndex = times.FindIndex(endOfPeriod);
            result.Add(endIndex - startIndex);
            startIndex = endIndex;
        }

        return result;
    }
}

public static class Extensions
{
    public static int FindIndex(this IList<int> list, int target)
    {
        var left = 0;
        var right = list.Count;
        
        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (list[mid] >= target)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}
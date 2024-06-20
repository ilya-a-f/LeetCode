public class TweetCounts
{
    private Dictionary<string, IList<int>> dict = new();

    public void RecordTweet(string tweetName, int time)
    {
        if (!dict.TryGetValue(tweetName, out var times))
            dict[tweetName] = times = [];

        var index = times.BinarySearch(time);
        times.Insert(index, time);
    }

    public IList<int> GetTweetCountsPerFrequency(
        string freq, string tweetName, int startTime, int endTime)
    {
        if (!dict.TryGetValue(tweetName, out var times))
            times = [];

        var period = freq switch
        {
            "day" => 24 * 60 * 60,
            "hour" => 60 * 60,
            "minute" => 60,
        };

        var result = new List<int>();
        var startIndex = times.BinarySearch(startTime);

        for (var time = startTime; time <= endTime; time += period)
        {
            var endOfPeriod = Math.Min(time + period, endTime + 1);
            var endIndex = times.BinarySearch(endOfPeriod, startIndex);
            result.Add(endIndex - startIndex);
            startIndex = endIndex;
        }

        return result;
    }
}

public static class Extensions
{
    public static int BinarySearch(
        this IList<int> list, int target, int startFrom = 0)
    {
        var left = startFrom;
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
public class TweetCounts
{
    private Dictionary<string, List<int>> dict = new();

    public void RecordTweet(string tweetName, int time)
    {
        if (!dict.TryGetValue(tweetName, out var times))
            dict[tweetName] = times = new();

        var index = times.BinarySearch(t => t >= time);
        times.Insert(index, time);
    }

    public IList<int> GetTweetCountsPerFrequency(
        string freq, string tweetName, int startTime, int endTime)
    {
        if (!dict.TryGetValue(tweetName, out var times))
            times = new();

        var result = new List<int>();
        var period = GetPeriod(freq);

        //Console.WriteLine(string.Join(",", times));

        //Console.WriteLine($"startTime={startTime} endTime={endTime}");

        for (var currTime = startTime; currTime <= endTime; currTime += period)
        {
            var periodTime = Math.Min(currTime + period - 1, endTime);
            //Console.WriteLine($"    s={currTime} f={periodTime}");
            var startIndex = times.BinarySearch(t => t >= currTime);
            var endIndex = times.BinarySearch(t => t > periodTime);
            result.Add(endIndex - startIndex);
        }

        return result;

        int GetPeriod(string freq) => freq switch
        {
            "day" => 24 * 60 * 60,
            "hour" => 60 * 60,
            "minute" => 60,
        };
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
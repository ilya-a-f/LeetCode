public class Logger
{
    Dictionary<string, int> dict = new();
    
    public bool ShouldPrintMessage(int timestamp, string message)
    {
        if (!dict.TryGetValue(message, out var prev))
        {
            dict[message] = timestamp;
            return true;
        }

        if (timestamp - prev < 10)
        {
            return false;
        }

        dict[message] = timestamp;
        return true;
    }
}
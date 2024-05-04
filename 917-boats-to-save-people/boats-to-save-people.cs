public class Solution
{
    public int NumRescueBoats(int[] people, int limit)
    {
        var result = 0;
        var span = people.AsSpan();
        span.Sort();

        while (span.Length > 1)
        {
            var i = span[0] <= limit - span[^1] ? 1 : 0;
            span = span[i..^1];
            result += 1;
        }

        return result + span.Length;
    }
}
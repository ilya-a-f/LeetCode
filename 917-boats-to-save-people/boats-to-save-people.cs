public class Solution
{
    public int NumRescueBoats(int[] people, int limit)
    {
        var result = 0;
        var span = people.AsSpan();
        span.Sort();

        while (!span.IsEmpty)
        {
            var i = span.Length > 1 && span[0] + span[^1] <= limit ? 1 : 0;
            span = span[i..^1];
            result += 1;
        }

        return result;
    }
}
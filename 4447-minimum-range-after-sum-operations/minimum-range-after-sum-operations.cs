public class Solution
{
    public int MinRange(int a, int b, int c)
    {
        Span<int> span = [a, b, c];
        span.Sort();

        while (span[0] + span[1] < span[2])
        {
            span[2] = span[0] + span[1];
            //span.Sort();
        }

        return span[2] - span[0];

        // void Print(ReadOnlySpan<int> span)
        // {
        //     var buf = "";

        //     foreach (var num in span)
        //         buf += num + ", ";
            
        //     Console.WriteLine(buf);
        // }
    }
}
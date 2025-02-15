public class Solution
{
    public int ButtonWithLongestTime(int[][] events)
    {
        var time = 0;
        var result = (Time: int.MaxValue, Button: int.MaxValue);

        foreach (var @event in events)
        {
            if ((time - @event[1], @event[0]).CompareTo(result) < 0)
                result = (time - @event[1], @event[0]);

            time = @event[1];
        }

        return result.Button; 
    }
}